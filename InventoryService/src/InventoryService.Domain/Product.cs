namespace InventoryService.Domain;

public class Product
{
    public Guid ProductId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string SKU { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public StockLevel Stock { get; private set; } = null!;

    public static Product Create(string name, string sku, decimal price, string description, int initialQuantity, int reorderThreshold)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("SKU is required.", nameof(sku));

        return new Product
        {
            ProductId = Guid.NewGuid(),
            Name = name,
            SKU = sku,
            Price = price,
            Description = description,
            Stock = new StockLevel(initialQuantity, reorderThreshold)
        };
    }

    public void AdjustStock(int quantityChange)
    {
        Stock = Stock.Adjust(quantityChange);
    }

    public bool NeedsReorder => Stock.NeedsReorder;
}
