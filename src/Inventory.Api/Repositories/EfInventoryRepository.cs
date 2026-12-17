using Inventory.Api.Data;
using Inventory.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Api.Repositories;

/// <summary>Реалізація сховища на PostgreSQL через EF Core (ЛР3).</summary>
public class EfInventoryRepository : IInventoryRepository
{
    private readonly InventoryDbContext _db;

    public EfInventoryRepository(InventoryDbContext db) => _db = db;

    public void AddProduct(Product product)
    {
        _db.Products.Add(product);
        _db.SaveChanges();
    }

    public Product? GetProduct(Guid id) => _db.Products.Find(id);

    public Product? GetProductBySku(string sku)
    {
        var normalized = sku.ToLower();
        return _db.Products.FirstOrDefault(p => p.Sku.ToLower() == normalized);
    }

    public IReadOnlyList<Product> GetProducts() => _db.Products.OrderBy(p => p.Sku).ToList();

    public IReadOnlyList<Product> SearchProducts(string text)
    {
        // Регістр параметра не має залежати від культури сервера
        var normalized = text.ToLowerInvariant();
        return _db.Products
            .Where(p => p.Sku.ToLower().Contains(normalized) || p.Name.ToLower().Contains(normalized))
            .OrderBy(p => p.Sku)
            .ToList();
    }

    public void UpdateProduct(Product product)
    {
        _db.Products.Update(product);
        _db.SaveChanges();
    }

    public void AddWarehouse(Warehouse warehouse)
    {
        _db.Warehouses.Add(warehouse);
        _db.SaveChanges();
    }

    public Warehouse? GetWarehouse(Guid id) => _db.Warehouses.Find(id);

    public IReadOnlyList<Warehouse> GetWarehouses() => _db.Warehouses.OrderBy(w => w.Name).ToList();

    public int GetBalance(Guid productId, Guid warehouseId) =>
        _db.StockBalances.Find(productId, warehouseId)?.Quantity ?? 0;

    public void SetBalance(Guid productId, Guid warehouseId, int quantity)
    {
        var balance = _db.StockBalances.Find(productId, warehouseId);
        if (balance is null)
            _db.StockBalances.Add(new StockBalance { ProductId = productId, WarehouseId = warehouseId, Quantity = quantity });
        else
            balance.Quantity = quantity;
        _db.SaveChanges();
    }

    public IReadOnlyDictionary<Guid, int> GetBalancesByWarehouse(Guid productId) =>
        _db.StockBalances.Where(b => b.ProductId == productId)
            .ToDictionary(b => b.WarehouseId, b => b.Quantity);

    public void AddOperation(StockOperation operation)
    {
        _db.StockOperations.Add(operation);
        _db.SaveChanges();
    }

    public IReadOnlyList<StockOperation> GetOperations() =>
        _db.StockOperations
            .OrderBy(o => EF.Property<long>(o, InventoryDbContext.SequenceColumn))
            .ToList();

    public void AddReplenishmentRequest(ReplenishmentRequest request)
    {
        _db.ReplenishmentRequests.Add(request);
        _db.SaveChanges();
    }

    public IReadOnlyList<ReplenishmentRequest> GetReplenishmentRequests() =>
        _db.ReplenishmentRequests.OrderBy(r => r.CreatedAt).ToList();

    public void UpdateReplenishmentRequest(ReplenishmentRequest request)
    {
        _db.ReplenishmentRequests.Update(request);
        _db.SaveChanges();
    }
}
