using Inventory.Api.Models;
using Inventory.Api.Repositories;

namespace Inventory.Api.Services;

/// <summary>
/// TDD, крок RED: сервіс оголошено, але логіку ще не реалізовано.
/// Тести в Inventory.Tests описують очікувану поведінку і зараз падають.
/// </summary>
public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;
    private readonly TimeProvider _time;

    public InventoryService(IInventoryRepository repository, TimeProvider? time = null)
    {
        _repository = repository;
        _time = time ?? TimeProvider.System;
    }

    public Product CreateProduct(string sku, string name, int minimumStock = 0) => throw new NotImplementedException();
    public Product GetProduct(Guid productId) => throw new NotImplementedException();
    public IReadOnlyList<Product> GetProducts() => throw new NotImplementedException();
    public Warehouse CreateWarehouse(string name) => throw new NotImplementedException();
    public IReadOnlyList<Warehouse> GetWarehouses() => throw new NotImplementedException();
    public StockOperation Receive(Guid productId, Guid warehouseId, int quantity, string? comment = null) => throw new NotImplementedException();
    public StockOperation WriteOff(Guid productId, Guid warehouseId, int quantity, string? comment = null) => throw new NotImplementedException();
    public TransferResult Transfer(Guid productId, Guid fromWarehouseId, Guid toWarehouseId, int quantity) => throw new NotImplementedException();
    public int GetAvailableQuantity(Guid productId, Guid warehouseId) => throw new NotImplementedException();
    public int GetTotalQuantity(Guid productId) => throw new NotImplementedException();
    public bool IsAvailable(Guid productId, Guid warehouseId, int quantity) => throw new NotImplementedException();
    public void SetMinimumStock(Guid productId, int minimumStock) => throw new NotImplementedException();
    public IReadOnlyList<ReplenishmentRequest> GetReplenishmentRequests(bool openOnly = false) => throw new NotImplementedException();
    public IReadOnlyList<StockOperation> GetHistory(Guid? productId = null, Guid? warehouseId = null) => throw new NotImplementedException();
}
