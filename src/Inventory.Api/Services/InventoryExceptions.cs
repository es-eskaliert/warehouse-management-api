namespace Inventory.Api.Services;

/// <summary>Базовий виняток доменної логіки складу.</summary>
public abstract class InventoryException : Exception
{
    protected InventoryException(string message) : base(message) { }
}

/// <summary>Сутність не знайдено (товар або склад).</summary>
public class NotFoundException : InventoryException
{
    public NotFoundException(string entity, Guid id)
        : base($"{entity} з ідентифікатором {id} не знайдено.") { }
}

/// <summary>Недостатньо товару на складі для списання чи переміщення.</summary>
public class InsufficientStockException : InventoryException
{
    public int Available { get; }
    public int Requested { get; }

    public InsufficientStockException(int available, int requested)
        : base($"Недостатньо товару: доступно {available}, запитано {requested}.")
    {
        Available = available;
        Requested = requested;
    }
}

/// <summary>Товар з таким артикулом уже існує.</summary>
public class DuplicateSkuException : InventoryException
{
    public DuplicateSkuException(string sku)
        : base($"Товар з артикулом '{sku}' уже існує.") { }
}
