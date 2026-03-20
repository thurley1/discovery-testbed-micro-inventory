namespace InventoryService.Domain;

public class StockLevel : IEquatable<StockLevel>
{
    public int Quantity { get; }
    public int ReorderThreshold { get; }

    public StockLevel(int quantity, int reorderThreshold)
    {
        if (quantity < 0) throw new ArgumentException("Quantity cannot be negative.", nameof(quantity));
        if (reorderThreshold < 0) throw new ArgumentException("Reorder threshold cannot be negative.", nameof(reorderThreshold));

        Quantity = quantity;
        ReorderThreshold = reorderThreshold;
    }

    public bool NeedsReorder => Quantity <= ReorderThreshold;

    public StockLevel Adjust(int quantityChange)
    {
        var newQuantity = Quantity + quantityChange;
        if (newQuantity < 0) throw new InvalidOperationException("Insufficient stock.");
        return new StockLevel(newQuantity, ReorderThreshold);
    }

    public bool Equals(StockLevel? other) =>
        other is not null && Quantity == other.Quantity && ReorderThreshold == other.ReorderThreshold;

    public override bool Equals(object? obj) => Equals(obj as StockLevel);
    public override int GetHashCode() => HashCode.Combine(Quantity, ReorderThreshold);
}
