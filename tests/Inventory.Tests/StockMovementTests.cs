using Inventory.Api.Models;
using Inventory.Api.Services;

namespace Inventory.Tests;

/// <summary>US-2. Як комірник, я хочу оформлювати надходження, списання і переміщення, щоб залишки були актуальні.</summary>
public class StockMovementTests : InventoryTestBase
{
    [Fact]
    public void Receive_IncreasesBalance()
    {
        Service.Receive(Laptop.Id, Kyiv.Id, 10);
        Service.Receive(Laptop.Id, Kyiv.Id, 5);

        Assert.Equal(15, Service.GetAvailableQuantity(Laptop.Id, Kyiv.Id));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Receive_NonPositiveQuantity_ThrowsArgumentOutOfRange(int quantity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Service.Receive(Laptop.Id, Kyiv.Id, quantity));
    }

    [Fact]
    public void Receive_UnknownWarehouse_ThrowsNotFound()
    {
        Assert.Throws<NotFoundException>(() => Service.Receive(Laptop.Id, Guid.NewGuid(), 1));
    }

    [Fact]
    public void WriteOff_DecreasesBalance()
    {
        Service.Receive(Laptop.Id, Kyiv.Id, 10);

        var operation = Service.WriteOff(Laptop.Id, Kyiv.Id, 4, "Брак");

        Assert.Equal(6, Service.GetAvailableQuantity(Laptop.Id, Kyiv.Id));
        Assert.Equal(OperationType.WriteOff, operation.Type);
        Assert.Equal(6, operation.BalanceAfter);
    }

    [Fact]
    public void WriteOff_MoreThanAvailable_ThrowsAndKeepsBalance()
    {
        Service.Receive(Laptop.Id, Kyiv.Id, 3);

        var ex = Assert.Throws<InsufficientStockException>(() => Service.WriteOff(Laptop.Id, Kyiv.Id, 5));

        Assert.Equal(3, ex.Available);
        Assert.Equal(3, Service.GetAvailableQuantity(Laptop.Id, Kyiv.Id));
    }

    [Fact]
    public void Transfer_MovesQuantityBetweenWarehouses()
    {
        Service.Receive(Laptop.Id, Kyiv.Id, 10);

        var result = Service.Transfer(Laptop.Id, Kyiv.Id, Lviv.Id, 7);

        Assert.Equal(3, Service.GetAvailableQuantity(Laptop.Id, Kyiv.Id));
        Assert.Equal(7, Service.GetAvailableQuantity(Laptop.Id, Lviv.Id));
        Assert.Equal(OperationType.TransferOut, result.Outgoing.Type);
        Assert.Equal(OperationType.TransferIn, result.Incoming.Type);
    }

    [Fact]
    public void Transfer_ToSameWarehouse_ThrowsArgumentException()
    {
        Service.Receive(Laptop.Id, Kyiv.Id, 10);

        Assert.Throws<ArgumentException>(() => Service.Transfer(Laptop.Id, Kyiv.Id, Kyiv.Id, 1));
    }

    [Fact]
    public void Transfer_Insufficient_ChangesNothing()
    {
        Service.Receive(Laptop.Id, Kyiv.Id, 2);

        Assert.Throws<InsufficientStockException>(() => Service.Transfer(Laptop.Id, Kyiv.Id, Lviv.Id, 5));

        Assert.Equal(2, Service.GetAvailableQuantity(Laptop.Id, Kyiv.Id));
        Assert.Equal(0, Service.GetAvailableQuantity(Laptop.Id, Lviv.Id));
    }
}
