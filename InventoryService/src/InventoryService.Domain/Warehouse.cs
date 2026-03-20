namespace InventoryService.Domain;

public class Warehouse
{
    public Guid WarehouseId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    public static Warehouse Create(string name, string location)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));

        return new Warehouse
        {
            WarehouseId = Guid.NewGuid(),
            Name = name,
            Location = location,
            IsActive = true
        };
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
