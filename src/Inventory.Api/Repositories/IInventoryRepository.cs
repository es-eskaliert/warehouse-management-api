using Inventory.Api.Models;

namespace Inventory.Api.Repositories;

/// <summary>Сховище даних складу.</summary>
public interface IInventoryRepository
{
    void AddProduct(Product product);
    Product? GetProduct(Guid id);
    Product? GetProductBySku(string sku);
    IReadOnlyList<Product> GetProducts();

    /// <summary>Товари, артикул або назва яких містить текст (без урахування регістру), за артикулом.</summary>
    IReadOnlyList<Product> SearchProducts(string text);
    void UpdateProduct(Product product);

    void AddWarehouse(Warehouse warehouse);
    Warehouse? GetWarehouse(Guid id);
    IReadOnlyList<Warehouse> GetWarehouses();

    int GetBalance(Guid productId, Guid warehouseId);
    void SetBalance(Guid productId, Guid warehouseId, int quantity);
    IReadOnlyDictionary<Guid, int> GetBalancesByWarehouse(Guid productId);

    void AddOperation(StockOperation operation);
    IReadOnlyList<StockOperation> GetOperations();

    void AddReplenishmentRequest(ReplenishmentRequest request);
    IReadOnlyList<ReplenishmentRequest> GetReplenishmentRequests();
    void UpdateReplenishmentRequest(ReplenishmentRequest request);
}
