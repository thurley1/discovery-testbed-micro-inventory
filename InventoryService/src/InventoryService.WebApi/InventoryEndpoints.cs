namespace InventoryService.WebApi;

public static class InventoryEndpoints
{
    public static RouteGroupBuilder MapInventoryEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}", (Guid id) =>
        {
            // Stub: fetch product by ID
            return Results.Ok(new { ProductId = id, Name = "Stub Product" });
        });

        group.MapPost("/", (AddProductRequest request) =>
        {
            // Stub: add a new product
            var productId = Guid.NewGuid();
            return Results.Created($"/api/products/{productId}", new { ProductId = productId });
        });

        group.MapPost("/{id:guid}/adjust-stock", (Guid id, AdjustStockRequest request) =>
        {
            // Stub: adjust stock level
            return Results.Ok(new { ProductId = id, QuantityChange = request.QuantityChange });
        });

        group.MapGet("/low-stock", () =>
        {
            // Stub: get products below reorder threshold
            return Results.Ok(Array.Empty<object>());
        });

        group.MapGet("/sku/{sku}", (string sku) =>
        {
            // Stub: find product by SKU
            return Results.Ok(new { SKU = sku });
        });

        return group;
    }
}

public record AddProductRequest(string Name, string SKU, decimal Price, string Description, int InitialQuantity, int ReorderThreshold);
public record AdjustStockRequest(int QuantityChange);
