namespace Inventory.Api.Models;

public enum ReplenishmentStatus
{
    Open,
    Fulfilled
}

/// <summary>Запит на поповнення, що створюється автоматично, коли залишок падає нижче мінімуму.</summary>
public class ReplenishmentRequest
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ProductId { get; init; }
    public Guid WarehouseId { get; init; }

    /// <summary>Кількість, якої бракує до мінімального залишку на момент створення.</summary>
    public int RequestedQuantity { get; init; }

    public ReplenishmentStatus Status { get; set; } = ReplenishmentStatus.Open;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? FulfilledAt { get; set; }
}
