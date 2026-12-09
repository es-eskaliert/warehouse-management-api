using System.ComponentModel.DataAnnotations;

namespace Inventory.Api.Dtos;

public record CreateProductRequest(
    [Required] string Sku,
    [Required] string Name,
    [Range(0, int.MaxValue)] int MinimumStock = 0);

public record CreateWarehouseRequest([Required] string Name);

public record StockMovementRequest(
    Guid ProductId,
    Guid WarehouseId,
    [Range(1, int.MaxValue)] int Quantity,
    string? Comment = null);

public record TransferRequest(
    Guid ProductId,
    Guid FromWarehouseId,
    Guid ToWarehouseId,
    [Range(1, int.MaxValue)] int Quantity);

public record SetMinimumStockRequest([Range(0, int.MaxValue)] int MinimumStock);

public record AvailabilityResponse(Guid ProductId, Guid WarehouseId, int Available, int Requested, bool IsAvailable);

public record StockSummaryResponse(Guid ProductId, int Total, IReadOnlyDictionary<Guid, int> ByWarehouse);
