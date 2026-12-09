namespace Inventory.Api.Models;

/// <summary>Товар (номенклатурна одиниця).</summary>
public class Product
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Артикул, унікальний у системі.</summary>
    public string Sku { get; init; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>Мінімальний залишок на кожному складі. 0 — контроль вимкнено.</summary>
    public int MinimumStock { get; set; }
}
