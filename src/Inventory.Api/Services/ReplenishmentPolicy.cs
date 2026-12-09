using Inventory.Api.Models;
using Inventory.Api.Repositories;

namespace Inventory.Api.Services;

/// <summary>
/// Правило автоматичного поповнення: відкриває запит, коли залишок нижче мінімуму,
/// і закриває його, коли залишок відновлено. Винесено з InventoryService на кроці REFACTOR.
/// </summary>
public class ReplenishmentPolicy
{
    private readonly IInventoryRepository _repository;
    private readonly TimeProvider _time;

    public ReplenishmentPolicy(IInventoryRepository repository, TimeProvider time)
    {
        _repository = repository;
        _time = time;
    }

    /// <summary>Перевіряє залишок товару на складі і створює або закриває запит на поповнення.</summary>
    public void Evaluate(Product product, Guid warehouseId, int balance)
    {
        var openRequests = _repository.GetReplenishmentRequests()
            .Where(r => r.ProductId == product.Id && r.WarehouseId == warehouseId && r.Status == ReplenishmentStatus.Open)
            .ToList();

        if (balance < product.MinimumStock)
        {
            if (openRequests.Count == 0)
            {
                _repository.AddReplenishmentRequest(new ReplenishmentRequest
                {
                    ProductId = product.Id,
                    WarehouseId = warehouseId,
                    RequestedQuantity = product.MinimumStock - balance,
                    CreatedAt = _time.GetUtcNow()
                });
            }
            return;
        }

        foreach (var request in openRequests)
        {
            request.Status = ReplenishmentStatus.Fulfilled;
            request.FulfilledAt = _time.GetUtcNow();
            _repository.UpdateReplenishmentRequest(request);
        }
    }
}
