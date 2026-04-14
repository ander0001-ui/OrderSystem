namespace OrderSystem.Services;

using OrderSystem.Models;

/// <summary>
/// Gera novas ordens com validação e notificações.
/// </summary>
public interface IGeradorOdem
{
    Ordem CriarNovaOdem(RequisicaoCriacaoOdem request);
}

public class GeradorOdem : IGeradorOdem
{
    private readonly IAcumuladorOdem _accumulator;
    private readonly INotificadorOdem _notifier;

    public GeradorOdem(IAcumuladorOdem accumulator, INotificadorOdem notifier)
    {
        _accumulator = accumulator ?? throw new ArgumentNullException(nameof(accumulator));
        _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
    }

    public Ordem CriarNovaOdem(RequisicaoCriacaoOdem request)
    {
        ValidarRequisicao(request);

        var order = new Ordem(request.Symbol, request.Side, request.Quantity, request.Price);
        
        _accumulator.AdicionarOdem(order);
        _notifier.NotificarNovaOdem(order);

        return order;
    }

    private static void ValidarRequisicao(RequisicaoCriacaoOdem request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var validSymbols = new[] { "PETR4", "VALE3", "VIA4" };
        if (!validSymbols.Contains(request.Symbol))
            throw new ArgumentException($"Símbolo deve ser um de: {string.Join(", ", validSymbols)}", nameof(request.Symbol));
    }
}

/// <summary>
/// Requisição para criar uma nova ordem.
/// </summary>
public class RequisicaoCriacaoOdem
{
    public required string Symbol { get; set; }
    public LadoOdem Side { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
}

/// <summary>
/// Interface para notificar sobre novas ordens.
/// </summary>
public interface INotificadorOdem
{
    void NotificarNovaOdem(Ordem order);
}
