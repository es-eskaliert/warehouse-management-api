namespace Inventory.Api.Models;

public enum OperationType
{
    Receipt,
    WriteOff,
    TransferOut,
    TransferIn
}

/// <summary>Запис історії складських операцій.</summary>
public class StockOperation
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public OperationType Type { get; init; }
    public Guid ProductId { get; init; }
    public Guid WarehouseId { get; init; }
    public int Quantity { get; init; }

    /// <summary>Залишок на складі після операції.</summary>
    public int BalanceAfter { get; init; }

    public DateTimeOffset Timestamp { get; init; }
    public string? Comment { get; init; }
}
