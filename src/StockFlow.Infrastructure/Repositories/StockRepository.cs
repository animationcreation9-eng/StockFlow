using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Infrastructure.Persistence;

namespace StockFlow.Infrastructure.Repositories;

public class StockRepository(AppDbContext context)
    : IStockRepository
{
    public async Task<Product?> GetProductAsync(
        int productId,
        CancellationToken ct)
    {
        return await context.Products
            .FirstOrDefaultAsync(
                p => p.Id == productId, ct);
    }

    public async Task AddMovementAsync(
        StockMovement movement,
        CancellationToken ct)
    {
        await context.StockMovements.AddAsync(
            movement, ct);
    }

    public async Task<IReadOnlyList<StockMovement>>
        GetHistoryAsync(int productId, CancellationToken ct)
    {
        return await context.StockMovements
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.Date)
            .ToListAsync(ct);
    }

    public async Task SaveChangesAsync(
        CancellationToken ct)
    {
        await context.SaveChangesAsync(ct);
    }
}