using Inventory.Api.Models;
using Inventory.Api.Repositories;
using Inventory.Api.Services;

namespace Inventory.Tests;

/// <summary>Спільне налаштування для тестів: сервіс, два склади і один товар.</summary>
public abstract class InventoryTestBase
{
    protected readonly InventoryService Service;
    protected readonly Warehouse Kyiv;
    protected readonly Warehouse Lviv;
    protected readonly Product Laptop;

    protected InventoryTestBase()
    {
        Service = new InventoryService(new InMemoryInventoryRepository());
        Kyiv = Service.CreateWarehouse("Склад Київ");
        Lviv = Service.CreateWarehouse("Склад Львів");
        Laptop = Service.CreateProduct("LAP-001", "Ноутбук");
    }
}
