using Inventory.Api.Models;

namespace Inventory.Tests;

/// <summary>US-4. Як менеджер, я хочу задавати мінімальний залишок і бачити історію, щоб вчасно поповнювати склад.</summary>
public class ReplenishmentAndHistoryTests : InventoryTestBase
{
    [Fact]
    public void WriteOff_BelowMinimum_CreatesReplenishmentRequest()
    {
        Service.SetMinimumStock(Laptop.Id, 5);
        Service.Receive(Laptop.Id, Kyiv.Id, 8);

        Service.WriteOff(Laptop.Id, Kyiv.Id, 6);

        var request = Assert.Single(Service.GetReplenishmentRequests(openOnly: true));
        Assert.Equal(Kyiv.Id, request.WarehouseId);
        Assert.Equal(3, request.RequestedQuantity);
    }

    [Fact]
    public void RepeatedWriteOffs_DoNotDuplicateOpenRequest()
    {
        Service.SetMinimumStock(Laptop.Id, 5);
        Service.Receive(Laptop.Id, Kyiv.Id, 8);

        Service.WriteOff(Laptop.Id, Kyiv.Id, 4);
        Service.WriteOff(Laptop.Id, Kyiv.Id, 2);

        Assert.Single(Service.GetReplenishmentRequests(openOnly: true));
    }

    [Fact]
    public void Receive_UpToMinimum_FulfillsOpenRequest()
    {
        Service.SetMinimumStock(Laptop.Id, 5);
        Service.Receive(Laptop.Id, Kyiv.Id, 6);
        Service.WriteOff(Laptop.Id, Kyiv.Id, 4);

        Service.Receive(Laptop.Id, Kyiv.Id, 10);

        Assert.Empty(Service.GetReplenishmentRequests(openOnly: true));
        Assert.Equal(ReplenishmentStatus.Fulfilled, Service.GetReplenishmentRequests().Single().Status);
    }

    [Fact]
    public void Transfer_SourceDropsBelowMinimum_CreatesRequestForSource()
    {
        Service.SetMinimumStock(Laptop.Id, 5);
        Service.Receive(Laptop.Id, Kyiv.Id, 10);

        Service.Transfer(Laptop.Id, Kyiv.Id, Lviv.Id, 7);

        var request = Assert.Single(Service.GetReplenishmentRequests(openOnly: true));
        Assert.Equal(Kyiv.Id, request.WarehouseId);
    }

    [Fact]
    public void SetMinimumStock_Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Service.SetMinimumStock(Laptop.Id, -1));
    }

    [Fact]
    public void GetHistory_ReturnsOperationsInOrderAndFiltersByWarehouse()
    {
        Service.Receive(Laptop.Id, Kyiv.Id, 10);
        Service.WriteOff(Laptop.Id, Kyiv.Id, 1);
        Service.Transfer(Laptop.Id, Kyiv.Id, Lviv.Id, 2);

        var all = Service.GetHistory(Laptop.Id);
        var lviv = Service.GetHistory(Laptop.Id, Lviv.Id);

        Assert.Equal(
            new[] { OperationType.Receipt, OperationType.WriteOff, OperationType.TransferOut, OperationType.TransferIn },
            all.Select(o => o.Type));
        Assert.Single(lviv);
        Assert.Equal(2, lviv[0].BalanceAfter);
    }
}
