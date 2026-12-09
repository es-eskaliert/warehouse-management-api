namespace Inventory.Tests;

/// <summary>US-3. Як менеджер, я хочу бачити залишки по складах і перевіряти доступну кількість, щоб приймати замовлення.</summary>
public class AvailabilityTests : InventoryTestBase
{
    [Fact]
    public void GetAvailableQuantity_NoOperations_ReturnsZero()
    {
        Assert.Equal(0, Service.GetAvailableQuantity(Laptop.Id, Kyiv.Id));
    }

    [Fact]
    public void GetTotalQuantity_SumsAllWarehouses()
    {
        Service.Receive(Laptop.Id, Kyiv.Id, 10);
        Service.Receive(Laptop.Id, Lviv.Id, 4);

        Assert.Equal(14, Service.GetTotalQuantity(Laptop.Id));
    }

    [Theory]
    [InlineData(5, true)]
    [InlineData(8, true)]
    [InlineData(9, false)]
    public void IsAvailable_ComparesWithBalance(int requested, bool expected)
    {
        Service.Receive(Laptop.Id, Kyiv.Id, 8);

        Assert.Equal(expected, Service.IsAvailable(Laptop.Id, Kyiv.Id, requested));
    }
}
