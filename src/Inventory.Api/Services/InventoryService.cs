using Inventory.Api.Models;
using Inventory.Api.Repositories;

namespace Inventory.Api.Services;

/// <summary>Бізнес-логіка складу: товари, рух товарів, залишки, поповнення, історія.</summary>
public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;
    private readonly TimeProvider _time;
    private readonly object _sync = new();

    public InventoryService(IInventoryRepository repository, TimeProvider? time = null)
    {
        _repository = repository;
        _time = time ?? TimeProvider.System;
    }

    public Product CreateProduct(string sku, string name, int minimumStock = 0)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("Артикул не може бути порожнім.", nameof(sku));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Назва не може бути порожньою.", nameof(name));
        if (minimumStock < 0)
            throw new ArgumentOutOfRangeException(nameof(minimumStock), "Мінімальний залишок не може бути від'ємним.");

        lock (_sync)
        {
            if (_repository.GetProductBySku(sku.Trim()) is not null)
                throw new DuplicateSkuException(sku.Trim());

            var product = new Product { Sku = sku.Trim(), Name = name.Trim(), MinimumStock = minimumStock };
            _repository.AddProduct(product);
            return product;
        }
    }

    public Product GetProduct(Guid productId) =>
        _repository.GetProduct(productId) ?? throw new NotFoundException("Товар", productId);

    public IReadOnlyList<Product> GetProducts() => _repository.GetProducts();

    public Warehouse CreateWarehouse(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Назва складу не може бути порожньою.", nameof(name));

        var warehouse = new Warehouse { Name = name.Trim() };
        _repository.AddWarehouse(warehouse);
        return warehouse;
    }

    public IReadOnlyList<Warehouse> GetWarehouses() => _repository.GetWarehouses();

    public StockOperation Receive(Guid productId, Guid warehouseId, int quantity, string? comment = null)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути додатною.");
        var product = GetProduct(productId);
        if (_repository.GetWarehouse(warehouseId) is null)
            throw new NotFoundException("Склад", warehouseId);

        lock (_sync)
        {
            var balance = _repository.GetBalance(productId, warehouseId) + quantity;
            _repository.SetBalance(productId, warehouseId, balance);
            var operation = new StockOperation
            {
                Type = OperationType.Receipt,
                ProductId = productId,
                WarehouseId = warehouseId,
                Quantity = quantity,
                BalanceAfter = balance,
                Timestamp = _time.GetUtcNow(),
                Comment = comment
            };
            _repository.AddOperation(operation);

            if (balance >= product.MinimumStock)
            {
                foreach (var request in _repository.GetReplenishmentRequests()
                             .Where(r => r.ProductId == productId && r.WarehouseId == warehouseId && r.Status == ReplenishmentStatus.Open))
                {
                    request.Status = ReplenishmentStatus.Fulfilled;
                    request.FulfilledAt = _time.GetUtcNow();
                }
            }
            return operation;
        }
    }

    public StockOperation WriteOff(Guid productId, Guid warehouseId, int quantity, string? comment = null)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути додатною.");
        var product = GetProduct(productId);
        if (_repository.GetWarehouse(warehouseId) is null)
            throw new NotFoundException("Склад", warehouseId);

        lock (_sync)
        {
            var available = _repository.GetBalance(productId, warehouseId);
            if (available < quantity)
                throw new InsufficientStockException(available, quantity);

            var balance = available - quantity;
            _repository.SetBalance(productId, warehouseId, balance);
            var operation = new StockOperation
            {
                Type = OperationType.WriteOff,
                ProductId = productId,
                WarehouseId = warehouseId,
                Quantity = quantity,
                BalanceAfter = balance,
                Timestamp = _time.GetUtcNow(),
                Comment = comment
            };
            _repository.AddOperation(operation);

            if (balance < product.MinimumStock &&
                !_repository.GetReplenishmentRequests().Any(r => r.ProductId == productId && r.WarehouseId == warehouseId && r.Status == ReplenishmentStatus.Open))
            {
                _repository.AddReplenishmentRequest(new ReplenishmentRequest
                {
                    ProductId = productId,
                    WarehouseId = warehouseId,
                    RequestedQuantity = product.MinimumStock - balance,
                    CreatedAt = _time.GetUtcNow()
                });
            }
            return operation;
        }
    }

    public TransferResult Transfer(Guid productId, Guid fromWarehouseId, Guid toWarehouseId, int quantity)
    {
        if (fromWarehouseId == toWarehouseId)
            throw new ArgumentException("Склад-джерело і склад-отримувач мають відрізнятися.");
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути додатною.");
        var product = GetProduct(productId);
        if (_repository.GetWarehouse(fromWarehouseId) is null)
            throw new NotFoundException("Склад", fromWarehouseId);
        if (_repository.GetWarehouse(toWarehouseId) is null)
            throw new NotFoundException("Склад", toWarehouseId);

        lock (_sync)
        {
            var available = _repository.GetBalance(productId, fromWarehouseId);
            if (available < quantity)
                throw new InsufficientStockException(available, quantity);

            var now = _time.GetUtcNow();
            var fromBalance = available - quantity;
            var toBalance = _repository.GetBalance(productId, toWarehouseId) + quantity;
            _repository.SetBalance(productId, fromWarehouseId, fromBalance);
            _repository.SetBalance(productId, toWarehouseId, toBalance);

            var outgoing = new StockOperation
            {
                Type = OperationType.TransferOut, ProductId = productId, WarehouseId = fromWarehouseId,
                Quantity = quantity, BalanceAfter = fromBalance, Timestamp = now
            };
            var incoming = new StockOperation
            {
                Type = OperationType.TransferIn, ProductId = productId, WarehouseId = toWarehouseId,
                Quantity = quantity, BalanceAfter = toBalance, Timestamp = now
            };
            _repository.AddOperation(outgoing);
            _repository.AddOperation(incoming);

            if (fromBalance < product.MinimumStock &&
                !_repository.GetReplenishmentRequests().Any(r => r.ProductId == productId && r.WarehouseId == fromWarehouseId && r.Status == ReplenishmentStatus.Open))
            {
                _repository.AddReplenishmentRequest(new ReplenishmentRequest
                {
                    ProductId = productId,
                    WarehouseId = fromWarehouseId,
                    RequestedQuantity = product.MinimumStock - fromBalance,
                    CreatedAt = now
                });
            }
            return new TransferResult(outgoing, incoming);
        }
    }

    public int GetAvailableQuantity(Guid productId, Guid warehouseId)
    {
        GetProduct(productId);
        if (_repository.GetWarehouse(warehouseId) is null)
            throw new NotFoundException("Склад", warehouseId);
        return _repository.GetBalance(productId, warehouseId);
    }

    public int GetTotalQuantity(Guid productId)
    {
        GetProduct(productId);
        return _repository.GetBalancesByWarehouse(productId).Values.Sum();
    }

    public bool IsAvailable(Guid productId, Guid warehouseId, int quantity) =>
        GetAvailableQuantity(productId, warehouseId) >= quantity;

    public void SetMinimumStock(Guid productId, int minimumStock)
    {
        if (minimumStock < 0)
            throw new ArgumentOutOfRangeException(nameof(minimumStock), "Мінімальний залишок не може бути від'ємним.");
        var product = GetProduct(productId);
        product.MinimumStock = minimumStock;
    }

    public IReadOnlyList<ReplenishmentRequest> GetReplenishmentRequests(bool openOnly = false) =>
        _repository.GetReplenishmentRequests()
            .Where(r => !openOnly || r.Status == ReplenishmentStatus.Open)
            .ToList();

    public IReadOnlyList<StockOperation> GetHistory(Guid? productId = null, Guid? warehouseId = null) =>
        _repository.GetOperations()
            .Where(o => productId is null || o.ProductId == productId)
            .Where(o => warehouseId is null || o.WarehouseId == warehouseId)
            .ToList();
}
