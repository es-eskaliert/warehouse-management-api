using Inventory.Api.Models;
using Inventory.Api.Repositories;

namespace Inventory.Api.Services;

/// <summary>Бізнес-логіка складу: товари, рух товарів, залишки, поповнення, історія.</summary>
public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;
    private readonly ReplenishmentPolicy _replenishment;
    private readonly TimeProvider _time;
    private readonly object _sync = new();

    public InventoryService(IInventoryRepository repository, TimeProvider? time = null)
    {
        _repository = repository;
        _time = time ?? TimeProvider.System;
        _replenishment = new ReplenishmentPolicy(repository, _time);
    }

    // ---------- US-1: товари та склади ----------

    public Product CreateProduct(string sku, string name, int minimumStock = 0)
    {
        sku = RequireText(sku, nameof(sku), "Артикул не може бути порожнім.");
        name = RequireText(name, nameof(name), "Назва не може бути порожньою.");
        RequireNonNegative(minimumStock, nameof(minimumStock));

        lock (_sync)
        {
            if (_repository.GetProductBySku(sku) is not null)
                throw new DuplicateSkuException(sku);

            var product = new Product { Sku = sku, Name = name, MinimumStock = minimumStock };
            _repository.AddProduct(product);
            return product;
        }
    }

    public Product GetProduct(Guid productId) =>
        _repository.GetProduct(productId) ?? throw new NotFoundException("Товар", productId);

    public IReadOnlyList<Product> GetProducts() => _repository.GetProducts();

    public IReadOnlyList<Product> SearchProducts(string? text) =>
        string.IsNullOrWhiteSpace(text) ? GetProducts() : _repository.SearchProducts(text.Trim());

    public Warehouse CreateWarehouse(string name)
    {
        var warehouse = new Warehouse { Name = RequireText(name, nameof(name), "Назва складу не може бути порожньою.") };
        _repository.AddWarehouse(warehouse);
        return warehouse;
    }

    public IReadOnlyList<Warehouse> GetWarehouses() => _repository.GetWarehouses();

    // ---------- US-2: рух товарів ----------

    public StockOperation Receive(Guid productId, Guid warehouseId, int quantity, string? comment = null)
    {
        RequirePositive(quantity);
        var product = GetProduct(productId);
        RequireWarehouse(warehouseId);

        lock (_sync)
        {
            var balance = _repository.GetBalance(productId, warehouseId) + quantity;
            return ApplyMovement(product, warehouseId, OperationType.Receipt, quantity, balance, _time.GetUtcNow(), comment);
        }
    }

    public StockOperation WriteOff(Guid productId, Guid warehouseId, int quantity, string? comment = null)
    {
        RequirePositive(quantity);
        var product = GetProduct(productId);
        RequireWarehouse(warehouseId);

        lock (_sync)
        {
            var balance = TakeFrom(productId, warehouseId, quantity);
            return ApplyMovement(product, warehouseId, OperationType.WriteOff, quantity, balance, _time.GetUtcNow(), comment);
        }
    }

    public TransferResult Transfer(Guid productId, Guid fromWarehouseId, Guid toWarehouseId, int quantity)
    {
        if (fromWarehouseId == toWarehouseId)
            throw new ArgumentException("Склад-джерело і склад-отримувач мають відрізнятися.");
        RequirePositive(quantity);
        var product = GetProduct(productId);
        RequireWarehouse(fromWarehouseId);
        RequireWarehouse(toWarehouseId);

        lock (_sync)
        {
            var now = _time.GetUtcNow();
            var fromBalance = TakeFrom(productId, fromWarehouseId, quantity);
            var toBalance = _repository.GetBalance(productId, toWarehouseId) + quantity;

            var outgoing = ApplyMovement(product, fromWarehouseId, OperationType.TransferOut, quantity, fromBalance, now);
            var incoming = ApplyMovement(product, toWarehouseId, OperationType.TransferIn, quantity, toBalance, now);
            return new TransferResult(outgoing, incoming);
        }
    }

    // ---------- US-3: залишки ----------

    public int GetAvailableQuantity(Guid productId, Guid warehouseId)
    {
        GetProduct(productId);
        RequireWarehouse(warehouseId);
        return _repository.GetBalance(productId, warehouseId);
    }

    public int GetTotalQuantity(Guid productId)
    {
        GetProduct(productId);
        return _repository.GetBalancesByWarehouse(productId).Values.Sum();
    }

    public bool IsAvailable(Guid productId, Guid warehouseId, int quantity) =>
        GetAvailableQuantity(productId, warehouseId) >= quantity;

    // ---------- US-4: мінімальний залишок, поповнення, історія ----------

    public void SetMinimumStock(Guid productId, int minimumStock)
    {
        RequireNonNegative(minimumStock, nameof(minimumStock));
        var product = GetProduct(productId);
        product.MinimumStock = minimumStock;
        _repository.UpdateProduct(product);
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

    // ---------- допоміжні методи ----------

    /// <summary>Перевіряє, що товару достатньо, і повертає залишок після вилучення.</summary>
    private int TakeFrom(Guid productId, Guid warehouseId, int quantity)
    {
        var available = _repository.GetBalance(productId, warehouseId);
        if (available < quantity)
            throw new InsufficientStockException(available, quantity);
        return available - quantity;
    }

    /// <summary>Зберігає новий залишок, записує операцію в історію і застосовує правило поповнення.</summary>
    private StockOperation ApplyMovement(Product product, Guid warehouseId, OperationType type,
        int quantity, int balanceAfter, DateTimeOffset timestamp, string? comment = null)
    {
        _repository.SetBalance(product.Id, warehouseId, balanceAfter);

        var operation = new StockOperation
        {
            Type = type,
            ProductId = product.Id,
            WarehouseId = warehouseId,
            Quantity = quantity,
            BalanceAfter = balanceAfter,
            Timestamp = timestamp,
            Comment = comment
        };
        _repository.AddOperation(operation);
        _replenishment.Evaluate(product, warehouseId, balanceAfter);
        return operation;
    }

    private void RequireWarehouse(Guid warehouseId)
    {
        if (_repository.GetWarehouse(warehouseId) is null)
            throw new NotFoundException("Склад", warehouseId);
    }

    private static string RequireText(string value, string paramName, string message) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException(message, paramName) : value.Trim();

    private static void RequirePositive(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути додатною.");
    }

    private static void RequireNonNegative(int value, string paramName)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(paramName, "Значення не може бути від'ємним.");
    }
}
