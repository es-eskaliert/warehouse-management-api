using Inventory.Api.Dtos;
using Inventory.Api.Models;
using Inventory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

/// <summary>Склади (US-1).</summary>
[ApiController]
[Route("api/warehouses")]
public class WarehousesController : ControllerBase
{
    private readonly IInventoryService _service;

    public WarehousesController(IInventoryService service) => _service = service;

    /// <summary>Список складів.</summary>
    [HttpGet]
    public ActionResult<IReadOnlyList<Warehouse>> GetAll() => Ok(_service.GetWarehouses());

    /// <summary>Створити склад.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public ActionResult<Warehouse> Create(CreateWarehouseRequest request)
    {
        var warehouse = _service.CreateWarehouse(request.Name);
        return Created($"/api/warehouses/{warehouse.Id}", warehouse);
    }
}
