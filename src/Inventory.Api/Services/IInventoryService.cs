using Inventory.Api.Models;

namespace Inventory.Api.Services;

/// <summary>Результат переміщення товару між складами.</summary>
public record TransferResult(StockOperation Outgoing, StockOperation Incoming);

/// <summary>Бізнес-логіка системи керування складом.</summary>
public interface IInventoryService
{
    // US-1: товари та склади
    Product CreateProduct(string sku, string name, int minimumStock = 0);
    Product GetProduct(Guid productId);
    IReadOnlyList<Product> GetProducts();

    /// <summary>Пошук товарів за частиною артикулу або назви. Порожній текст повертає всі товари.</summary>
    IReadOnlyList<Product> SearchProducts(string? text);
    Warehouse CreateWarehouse(string name);
    IReadOnlyList<Warehouse> GetWarehouses();

    // US-2: надходження, списання, переміщення
    StockOperation Receive(Guid productId, Guid warehouseId, int quantity, string? comment = null);
    StockOperation WriteOff(Guid productId, Guid warehouseId, int quantity, string? comment = null);
    TransferResult Transfer(Guid productId, Guid fromWarehouseId, Guid toWarehouseId, int quantity);

    // US-3: залишки та доступна кількість
    int GetAvailableQuantity(Guid productId, Guid warehouseId);
    int GetTotalQuantity(Guid productId);
    bool IsAvailable(Guid productId, Guid warehouseId, int quantity);

    // US-4: мінімальний залишок, поповнення, історія
    void SetMinimumStock(Guid productId, int minimumStock);
    IReadOnlyList<ReplenishmentRequest> GetReplenishmentRequests(bool openOnly = false);
    IReadOnlyList<StockOperation> GetHistory(Guid? productId = null, Guid? warehouseId = null);
}
