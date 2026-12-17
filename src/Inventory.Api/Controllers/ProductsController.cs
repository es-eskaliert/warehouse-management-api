using System.ComponentModel.DataAnnotations;
using Inventory.Api.Dtos;
using Inventory.Api.Models;
using Inventory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

/// <summary>Товари (US-1) і мінімальний залишок (US-4).</summary>
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IInventoryService _service;

    public ProductsController(IInventoryService service) => _service = service;

    /// <summary>Список товарів, за потреби відфільтрований за артикулом або назвою (FIR-35).</summary>
    /// <param name="search">Частина артикулу або назви, регістр не враховується. До 100 символів.</param>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<IReadOnlyList<Product>> GetAll(
        [FromQuery, StringLength(100)] string? search = null) =>
        Ok(_service.SearchProducts(search));

    /// <summary>Товар за ідентифікатором.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Product> Get(Guid id) => Ok(_service.GetProduct(id));

    /// <summary>Створити товар.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Product> Create(CreateProductRequest request)
    {
        var product = _service.CreateProduct(request.Sku, request.Name, request.MinimumStock);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }

    /// <summary>Встановити мінімальний залишок товару.</summary>
    [HttpPut("{id:guid}/minimum-stock")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult SetMinimumStock(Guid id, SetMinimumStockRequest request)
    {
        _service.SetMinimumStock(id, request.MinimumStock);
        return NoContent();
    }

    /// <summary>Залишки товару по всіх складах (US-3).</summary>
    [HttpGet("{id:guid}/stock")]
    public ActionResult<StockSummaryResponse> GetStock(Guid id)
    {
        var byWarehouse = _service.GetWarehouses()
            .ToDictionary(w => w.Id, w => _service.GetAvailableQuantity(id, w.Id));
        return Ok(new StockSummaryResponse(id, _service.GetTotalQuantity(id), byWarehouse));
    }
}
