using Inventory.Api.Controllers;
using Inventory.Api.Models;
using Inventory.Api.Repositories;
using Inventory.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Tests;

/// <summary>FIR-35. Як менеджер складу, я хочу шукати товари за частиною артикулу або назви.</summary>
public class ProductSearchTests
{
    private readonly InventoryService _service = new(new InMemoryInventoryRepository());

    public ProductSearchTests()
    {
        _service.CreateProduct("MON-002", "Монітор ігровий");
        _service.CreateProduct("LAP-001", "Ноутбук");
        _service.CreateProduct("MON-001", "Монітор офісний");
        _service.CreateProduct("CAB-010", "Кабель для LAP-станції");
    }

    private string[] Search(string? text) => _service.SearchProducts(text).Select(p => p.Sku).ToArray();

    [Theory]
    [InlineData("mon")]
    [InlineData("MON")]
    [InlineData("монітор")]
    [InlineData("МОНІТОР")]
    public void Search_IgnoresCase_InSkuAndName(string text)
    {
        Assert.Equal(new[] { "MON-001", "MON-002" }, Search(text));
    }

    [Fact]
    public void Search_MatchesSkuOrName_SortedBySku()
    {
        Assert.Equal(new[] { "CAB-010", "LAP-001" }, Search("lap"));
    }

    [Fact]
    public void Search_TrimsSpaces()
    {
        Assert.Equal(new[] { "LAP-001" }, Search("  ноутбук  "));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Search_WithoutText_ReturnsAllProducts(string? text)
    {
        Assert.Equal(4, Search(text).Length);
    }

    [Fact]
    public void Search_NothingFound_ReturnsEmptyList()
    {
        Assert.Empty(Search("принтер"));
    }

    [Fact]
    public void GetAll_NothingFound_Returns200WithEmptyList()
    {
        var result = new ProductsController(_service).GetAll("принтер");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Empty(Assert.IsAssignableFrom<IReadOnlyList<Product>>(ok.Value));
    }

    [Fact]
    public void GetAll_WithSearch_PassesTextToService()
    {
        var result = new ProductsController(_service).GetAll(" lap-0 ");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var products = Assert.IsAssignableFrom<IReadOnlyList<Product>>(ok.Value);
        Assert.Equal("LAP-001", Assert.Single(products).Sku);
    }
}
