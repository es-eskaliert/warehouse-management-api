using System.Collections.Concurrent;
using Inventory.Api.Models;

namespace Inventory.Api.Repositories;

/// <summary>Реалізація сховища в пам'яті (достатньо для ЛР2; БД — у наступних роботах).</summary>
public class InMemoryInventoryRepository : IInventoryRepository
{
    private readonly ConcurrentDictionary<Guid, Product> _products = new();
    private readonly ConcurrentDictionary<Guid, Warehouse> _warehouses = new();
    private readonly ConcurrentDictionary<(Guid ProductId, Guid WarehouseId), int> _balances = new();
    private readonly List<StockOperation> _operations = new();
    private readonly List<ReplenishmentRequest> _requests = new();
    private readonly object _sync = new();

    public void AddProduct(Product product) => _products[product.Id] = product;

    public Product? GetProduct(Guid id) => _products.GetValueOrDefault(id);

    public Product? GetProductBySku(string sku) =>
        _products.Values.FirstOrDefault(p => string.Equals(p.Sku, sku, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<Product> GetProducts() => _products.Values.OrderBy(p => p.Sku).ToList();

    public IReadOnlyList<Product> SearchProducts(string text) =>
        _products.Values
            .Where(p => p.Sku.Contains(text, StringComparison.OrdinalIgnoreCase)
                     || p.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => p.Sku)
            .ToList();

    /// <summary>Об'єкти в пам'яті змінюються за посиланням, окреме збереження не потрібне.</summary>
    public void UpdateProduct(Product product) => _products[product.Id] = product;

    public void AddWarehouse(Warehouse warehouse) => _warehouses[warehouse.Id] = warehouse;

    public Warehouse? GetWarehouse(Guid id) => _warehouses.GetValueOrDefault(id);

    public IReadOnlyList<Warehouse> GetWarehouses() => _warehouses.Values.OrderBy(w => w.Name).ToList();

    public int GetBalance(Guid productId, Guid warehouseId) =>
        _balances.GetValueOrDefault((productId, warehouseId));

    public void SetBalance(Guid productId, Guid warehouseId, int quantity) =>
        _balances[(productId, warehouseId)] = quantity;

    public IReadOnlyDictionary<Guid, int> GetBalancesByWarehouse(Guid productId) =>
        _balances.Where(kv => kv.Key.ProductId == productId)
                 .ToDictionary(kv => kv.Key.WarehouseId, kv => kv.Value);

    public void AddOperation(StockOperation operation)
    {
        lock (_sync) _operations.Add(operation);
    }

    public IReadOnlyList<StockOperation> GetOperations()
    {
        lock (_sync) return _operations.ToList();
    }

    public void AddReplenishmentRequest(ReplenishmentRequest request)
    {
        lock (_sync) _requests.Add(request);
    }

    public IReadOnlyList<ReplenishmentRequest> GetReplenishmentRequests()
    {
        lock (_sync) return _requests.ToList();
    }

    public void UpdateReplenishmentRequest(ReplenishmentRequest request)
    {
        // Запит у списку той самий об'єкт, зміни вже застосовано.
    }
}
