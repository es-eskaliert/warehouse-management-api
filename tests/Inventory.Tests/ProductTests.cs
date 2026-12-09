using Inventory.Api.Repositories;
using Inventory.Api.Services;

namespace Inventory.Tests;

/// <summary>US-1. Як комірник, я хочу створювати товари і склади, щоб вести їх облік.</summary>
public class ProductTests
{
    private readonly InventoryService _service = new(new InMemoryInventoryRepository());

    [Fact]
    public void CreateProduct_WithValidData_ReturnsProductWithId()
    {
        var product = _service.CreateProduct("LAP-001", "Ноутбук", 5);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("LAP-001", product.Sku);
        Assert.Equal("Ноутбук", product.Name);
        Assert.Equal(5, product.MinimumStock);
    }

    [Theory]
    [InlineData("", "Ноутбук")]
    [InlineData("LAP-001", "")]
    [InlineData("   ", "Ноутбук")]
    public void CreateProduct_WithEmptySkuOrName_ThrowsArgumentException(string sku, string name)
    {
        Assert.Throws<ArgumentException>(() => _service.CreateProduct(sku, name));
    }

    [Fact]
    public void CreateProduct_WithNegativeMinimum_ThrowsArgumentOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _service.CreateProduct("LAP-001", "Ноутбук", -1));
    }

    [Fact]
    public void CreateProduct_WithDuplicateSku_ThrowsDuplicateSkuException()
    {
        _service.CreateProduct("LAP-001", "Ноутбук");

        Assert.Throws<DuplicateSkuException>(() => _service.CreateProduct("lap-001", "Інший ноутбук"));
    }

    [Fact]
    public void GetProduct_Unknown_ThrowsNotFound()
    {
        Assert.Throws<NotFoundException>(() => _service.GetProduct(Guid.NewGuid()));
    }

    [Fact]
    public void CreateWarehouse_WithName_AppearsInList()
    {
        var warehouse = _service.CreateWarehouse("Склад Київ");

        Assert.Contains(_service.GetWarehouses(), w => w.Id == warehouse.Id);
    }
}
