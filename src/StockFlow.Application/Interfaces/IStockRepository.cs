using StockFlow.Domain.Entities;

namespace StockFlow.Application.Interfaces;

public interface IStockRepository
{
    Task<Product?> GetProductAsync(
         int productId,
         CancellationToken ct);

    Task AddMovementAsync(
        StockMovement movement,
        CancellationToken ct);

    Task<IReadOnlyList<StockMovement>> GetHistoryAsync(
        int productId,
        CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}