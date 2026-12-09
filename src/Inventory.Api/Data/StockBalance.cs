namespace Inventory.Api.Data;

/// <summary>Залишок товару на конкретному складі (таблиця stock_balances).</summary>
public class StockBalance
{
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public int Quantity { get; set; }
}
