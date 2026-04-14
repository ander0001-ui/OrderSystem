namespace OrderSystem.Services;

using OrderSystem.Models;

/// <summary>
/// Acumula ordens e calcula a exposição financeira por símbolo.
/// </summary>
public interface IAcumuladorOdem
{
    void AdicionarOdem(Ordem order);
    Dictionary<string, InfoExposicao> ObterExposicaoPorSimbolo();
    InfoExposicao ObterExposicao(string symbol);
}

public class AcumuladorOdem : IAcumuladorOdem
{
    private readonly Dictionary<string, List<Ordem>> _ordersBySymbol = new();
    private readonly object _lock = new();

    public void AdicionarOdem(Ordem order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        lock (_lock)
        {
            if (!_ordersBySymbol.ContainsKey(order.Symbol))
            {
                _ordersBySymbol[order.Symbol] = new List<Ordem>();
            }

            _ordersBySymbol[order.Symbol].Add(order);
        }
    }

    public Dictionary<string, InfoExposicao> ObterExposicaoPorSimbolo()
    {
        lock (_lock)
        {
            var exposures = new Dictionary<string, InfoExposicao>();

            foreach (var kvp in _ordersBySymbol)
            {
                exposures[kvp.Key] = CalcularExposicao(kvp.Value);
            }

            return exposures;
        }
    }

    public InfoExposicao ObterExposicao(string symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Símbolo não pode ser vazio.", nameof(symbol));

        lock (_lock)
        {
            if (!_ordersBySymbol.ContainsKey(symbol))
                return new InfoExposicao(0, 0, 0);

            return CalcularExposicao(_ordersBySymbol[symbol]);
        }
    }

    private static InfoExposicao CalcularExposicao(List<Ordem> orders)
    {
        decimal buyExposure = 0;
        decimal sellExposure = 0;

        foreach (var order in orders)
        {
            // Ignorar ordens canceladas
            if (order.Status == StatusOdem.Cancelada)
                continue;

            // Para ordens novas, usar quantidade total. Para parcialmente/totalmente preenchidas, usar executada
            decimal quantidadeParaCalculo = order.Status == StatusOdem.Nova 
                ? order.Quantity 
                : order.ExecutedQuantity;

            if (quantidadeParaCalculo <= 0)
                continue;

            decimal exposure = order.Price * quantidadeParaCalculo;

            if (order.Side == LadoOdem.Compra)
            {
                buyExposure += exposure;
            }
            else
            {
                sellExposure += exposure;
            }
        }

        decimal netExposure = buyExposure - sellExposure;
        return new InfoExposicao(buyExposure, sellExposure, netExposure);
    }
}

/// <summary>
/// Informações de exposição financeira de um símbolo.
/// </summary>
public class InfoExposicao
{
    public decimal BuyExposure { get; }
    public decimal SellExposure { get; }
    public decimal NetExposure { get; }

    public InfoExposicao(decimal buyExposure, decimal sellExposure, decimal netExposure)
    {
        BuyExposure = buyExposure;
        SellExposure = sellExposure;
        NetExposure = netExposure;
    }
}
