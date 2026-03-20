namespace InventoryService.Domain;

public class InventoryDomainService
{
    private readonly IProductRepository _repository;

    public InventoryDomainService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Product> AddProductAsync(string name, string sku, decimal price, string description, int initialQuantity, int reorderThreshold, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetBySkuAsync(sku, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException($"Product with SKU {sku} already exists.");

        var product = Product.Create(name, sku, price, description, initialQuantity, reorderThreshold);
        await _repository.AddAsync(product, cancellationToken);
        return product;
    }

    public async Task AdjustStockAsync(Guid productId, int quantityChange, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(productId, cancellationToken)
            ?? throw new InvalidOperationException($"Product {productId} not found.");
        product.AdjustStock(quantityChange);
        await _repository.SaveAsync(product, cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetLowStockProductsAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetLowStockAsync(cancellationToken);
    }
}
