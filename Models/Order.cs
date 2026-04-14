namespace OrderSystem.Models;

/// <summary>
/// Representa uma ordem de compra ou venda.
/// </summary>
public class Ordem
{
    public string OrderId { get; set; } = Guid.NewGuid().ToString();
    public string Symbol { get; set; }
    public LadoOdem Side { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal ExecutedQuantity { get; set; } = 0;
    public StatusOdem Status { get; set; } = StatusOdem.Nova;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Ordem(string symbol, LadoOdem side, decimal quantity, decimal price)
    {
        ValidateOrder(symbol, quantity, price);
        
        Symbol = symbol;
        Side = side;
        Quantity = quantity;
        Price = price;
    }

    private static void ValidateOrder(string symbol, decimal quantity, decimal price)
    {
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Símbolo não pode ser vazio.", nameof(symbol));

        if (quantity <= 0 || quantity >= 100_000)
            throw new ArgumentException("Quantidade deve ser positiva e menor que 100.000.", nameof(quantity));

        if (price <= 0 || price >= 1_000)
            throw new ArgumentException("Preço deve ser positivo e menor que 1.000.", nameof(price));

        if (!IsPriceMultipleOfPointZeroOne(price))
            throw new ArgumentException("Preço deve ser múltiplo de 0.01.", nameof(price));
    }

    private static bool IsPriceMultipleOfPointZeroOne(decimal price)
    {
        return (price * 100) % 1 == 0;
    }

    public void Execute(decimal executedQuantity)
    {
        if (executedQuantity < 0 || executedQuantity > Quantity)
            throw new ArgumentException("Quantidade executada inválida.", nameof(executedQuantity));

        ExecutedQuantity = executedQuantity;
        Status = executedQuantity == Quantity ? StatusOdem.Preenchida : StatusOdem.ParcialmPreenchida;
    }
}

public enum LadoOdem
{
    Compra,
    Venda
}

public enum StatusOdem
{
    Nova,
    ParcialmPreenchida,
    Preenchida,
    Cancelada
}
