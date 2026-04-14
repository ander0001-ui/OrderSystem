namespace OrderSystem.FIX;

using System.Net.Sockets;
using System.Text;
using OrderSystem.Models;
using OrderSystem.Services;

/// <summary>
/// Aplicação FIX que processa mensagens FIX 4.4
/// Integra com GeradorOdem para criar ordens
/// </summary>
public class FIXApplication
{
    private readonly IGeradorOdem _orderGenerator;
    private readonly ILogger<FIXApplication> _logger;

    public FIXApplication(IGeradorOdem orderGenerator, ILogger<FIXApplication> logger)
    {
        _orderGenerator = orderGenerator ?? throw new ArgumentNullException(nameof(orderGenerator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Processa uma mensagem FIX recebida
    /// </summary>
    public void ProcessMessage(string fixMessageStr, NetworkStream stream)
    {
        try
        {
            // Parser simples de mensagem FIX
            var fields = ParseFIXMessage(fixMessageStr);
            
            if (!fields.TryGetValue(35, out var msgType))
            {
                _logger.LogWarning("Mensagem FIX sem MsgType");
                return;
            }

            _logger.LogInformation("📥 Mensagem FIX recebida - Tipo: {MsgType}", msgType);

            switch (msgType)
            {
                case "D": // NewOrderSingle
                    ProcessNewOrderSingle(fields, stream);
                    break;

                case "F": // OrderCancelRequest
                    ProcessOrderCancel(fields, stream);
                    break;

                case "A": // Logon
                    SendHeartbeat(stream);
                    break;

                default:
                    _logger.LogWarning("⚠️ Tipo de mensagem não suportado: {MsgType}", msgType);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar mensagem FIX");
        }
    }

    /// <summary>
    /// Processa NewOrderSingle (tipo D)
    /// </summary>
    private void ProcessNewOrderSingle(Dictionary<int, string> fields, NetworkStream stream)
    {
        try
        {
            // Extrair campos
            fields.TryGetValue(11, out var clOrdId); // ClOrdID
            fields.TryGetValue(55, out var symbol);  // Symbol
            fields.TryGetValue(54, out var sideStr); // Side
            fields.TryGetValue(38, out var qtyStr);  // OrderQty
            fields.TryGetValue(44, out var priceStr); // Price

            clOrdId ??= Guid.NewGuid().ToString();

            if (string.IsNullOrEmpty(symbol) || string.IsNullOrEmpty(qtyStr) || string.IsNullOrEmpty(priceStr) ||
                !decimal.TryParse(qtyStr, System.Globalization.CultureInfo.InvariantCulture, out var quantity) || 
                !decimal.TryParse(priceStr, System.Globalization.CultureInfo.InvariantCulture, out var price))
            {
                SendExecutionReport(stream, clOrdId, "ERROR", '8', "Dados inválidos");
                return;
            }

            // Converter lado FIX
            var side = sideStr == "1" ? LadoOdem.Compra : LadoOdem.Venda;

            _logger.LogInformation("📋 Nova ordem: {Symbol} {Side} {Qty}@{Price}", 
                symbol, sideStr == "1" ? "Compra" : "Venda", quantity, price);

            var request = new RequisicaoCriacaoOdem
            {
                Symbol = symbol,
                Side = side,
                Quantity = quantity,
                Price = price
            };

            var ordem = _orderGenerator.CriarNovaOdem(request);

            SendExecutionReport(stream, clOrdId, ordem.OrderId, '0', "Ordem aceita");
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("❌ Erro de validação: {Message}", ex.Message);
            string? clOrdId = fields!.TryGetValue(11, out var val) ? val : null;
            SendExecutionReport(stream, clOrdId ?? "ERROR", "ERROR", '8', $"Erro: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar NewOrderSingle");
        }
    }

    /// <summary>
    /// Processa OrderCancelRequest (tipo F) - não implementado
    /// </summary>
    private void ProcessOrderCancel(Dictionary<int, string> fields, NetworkStream stream)
    {
        // TODO: Implementar cancelamento
    }

    /// <summary>
    /// Envia ExecutionReport
    /// </summary>
    private void SendExecutionReport(NetworkStream stream, string clOrdId, string orderId, char status, string text)
    {
        try
        {
            var sb = new StringBuilder();
            sb.Append($"8=FIX.4.4|");
            sb.Append($"35=8|");
            sb.Append($"49=SERVER|");
            sb.Append($"56=CLIENT|");
            sb.Append($"34=1|");
            sb.Append($"52={DateTime.UtcNow:yyyyMMddHHmmss}|");
            sb.Append($"11={clOrdId}|");
            sb.Append($"37={orderId}|");
            sb.Append($"39={status}|");
            sb.Append($"58={text}");

            var msg = sb.ToString();
            var bytes = Encoding.ASCII.GetBytes(msg + Environment.NewLine);
            stream.Write(bytes, 0, bytes.Length);

            _logger.LogInformation("📤 ExecutionReport enviado - ClOrdID: {ClOrdID}, Status: {Status}", clOrdId, status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar ExecutionReport");
        }
    }

    /// <summary>
    /// Envia Heartbeat
    /// </summary>
    public void SendHeartbeat(NetworkStream stream)
    {
        try
        {
            var msg = $"8=FIX.4.4|35=0|49=SERVER|56=CLIENT|34=1|52={DateTime.UtcNow:yyyyMMddHHmmss}";
            var bytes = Encoding.ASCII.GetBytes(msg + Environment.NewLine);
            stream.Write(bytes, 0, bytes.Length);

            _logger.LogDebug("💓 Heartbeat enviado");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar Heartbeat");
        }
    }

    /// <summary>
    /// Parser de mensagem FIX (formato tag=valor|tag=valor|...)
    /// </summary>
    private Dictionary<int, string> ParseFIXMessage(string message)
    {
        var fields = new Dictionary<int, string>();
        var parts = message.Trim().Split('|');

        foreach (var part in parts)
        {
            if (string.IsNullOrWhiteSpace(part)) continue;

            var kv = part.Split('=');
            if (kv.Length == 2 && int.TryParse(kv[0], out var tag))
            {
                fields[tag] = kv[1].TrimEnd('^').Trim();
            }
        }

        return fields;
    }
}
