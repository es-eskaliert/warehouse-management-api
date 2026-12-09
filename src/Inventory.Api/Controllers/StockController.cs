using Inventory.Api.Dtos;
using Inventory.Api.Models;
using Inventory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

/// <summary>Рух товарів (US-2) і перевірка доступної кількості (US-3).</summary>
[ApiController]
[Route("api/stock")]
public class StockController : ControllerBase
{
    private readonly IInventoryService _service;

    public StockController(IInventoryService service) => _service = service;

    /// <summary>Надходження товару на склад.</summary>
    [HttpPost("receipts")]
    public ActionResult<StockOperation> Receive(StockMovementRequest request) =>
        Ok(_service.Receive(request.ProductId, request.WarehouseId, request.Quantity, request.Comment));

    /// <summary>Списання товару зі складу.</summary>
    [HttpPost("write-offs")]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<StockOperation> WriteOff(StockMovementRequest request) =>
        Ok(_service.WriteOff(request.ProductId, request.WarehouseId, request.Quantity, request.Comment));

    /// <summary>Переміщення товару між складами.</summary>
    [HttpPost("transfers")]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<TransferResult> Transfer(TransferRequest request) =>
        Ok(_service.Transfer(request.ProductId, request.FromWarehouseId, request.ToWarehouseId, request.Quantity));

    /// <summary>Перевірити, чи є потрібна кількість товару на складі.</summary>
    [HttpGet("availability")]
    public ActionResult<AvailabilityResponse> Availability(Guid productId, Guid warehouseId, int quantity = 1)
    {
        var available = _service.GetAvailableQuantity(productId, warehouseId);
        return Ok(new AvailabilityResponse(productId, warehouseId, available, quantity, available >= quantity));
    }

    /// <summary>Історія операцій з фільтрами за товаром і складом (US-4).</summary>
    [HttpGet("history")]
    public ActionResult<IReadOnlyList<StockOperation>> History(Guid? productId, Guid? warehouseId) =>
        Ok(_service.GetHistory(productId, warehouseId));

    /// <summary>Запити на поповнення (US-4).</summary>
    [HttpGet("replenishment-requests")]
    public ActionResult<IReadOnlyList<ReplenishmentRequest>> Replenishment(bool openOnly = true) =>
        Ok(_service.GetReplenishmentRequests(openOnly));
}
