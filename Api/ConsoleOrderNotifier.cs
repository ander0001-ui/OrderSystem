namespace OrderSystem.Api;

using OrderSystem.Models;
using OrderSystem.Services;

/// <summary>
/// Implementação simples de notificador que imprime no console.
/// </summary>
public class NotificadorConsoleOdem : INotificadorOdem
{
    private readonly ILogger<NotificadorConsoleOdem> _logger;

    public NotificadorConsoleOdem(ILogger<NotificadorConsoleOdem> logger)
    {
        _logger = logger;
    }

    public void NotificarNovaOdem(Ordem order)
    {
        _logger.LogInformation(
            "Nova ordem criada - ID: {OrderId}, Símbolo: {Symbol}, Lado: {Side}, Qtd: {Quantity}, Preço: {Price}",
            order.OrderId,
            order.Symbol,
            order.Side,
            order.Quantity,
            order.Price);
    }
}
