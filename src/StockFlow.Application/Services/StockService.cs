
using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;

namespace StockFlow.Application.Services;

public class StockService(IStockRepository repository)
    : IStockService
{
    public async Task<MovementResultDto> RecordMovementAsync(
        int productId,
        MovementCreateDto dto,
        int userId,
        CancellationToken ct)
    {
        var product = await repository.GetProductAsync(
            productId, ct);

        if (product is null)
            throw new InvalidOperationException("Product not found.");

        if (dto.Quantity <= 0)
            throw new InvalidOperationException(
                "Quantity must be positive.");

        // Calculer le stock actuel à partir des mouvements
        var movements = await repository.GetHistoryAsync(
            productId, ct);

        int currentStock = 0;

        foreach (var movement in movements)
        {
            switch (movement.Type)
            {
                case MovementType.In:
                    currentStock += movement.Quantity;
                    break;

                case MovementType.Out:
                    currentStock -= movement.Quantity;
                    break;

                case MovementType.Adjust:
                    currentStock = movement.Quantity;
                    break;
            }
        }

        // Vérifier et enregistrer le mouvement
        switch (dto.Type)
        {
            case MovementType.In:
                currentStock += dto.Quantity;
                break;

            case MovementType.Out:
                if (currentStock < dto.Quantity)
                    throw new InvalidOperationException(
                        "Insufficient stock.");

                currentStock -= dto.Quantity;
                break;

            case MovementType.Adjust:
                currentStock = dto.Quantity;
                break;

            default:
                throw new InvalidOperationException(
                    "Invalid movement type.");
        }

        var movementToAdd = new StockMovement
        {
            ProductId = productId,
            Type = dto.Type,
            Quantity = dto.Quantity,
            Reason = dto.Reason,
            UserId = userId,
            Date = DateTime.UtcNow
        };

        await repository.AddMovementAsync(movementToAdd, ct);
        await repository.SaveChangesAsync(ct);

        return new MovementResultDto
        {
            Id = movementToAdd.Id,
            ProductId = movementToAdd.ProductId,
            Type = movementToAdd.Type,
            Quantity = movementToAdd.Quantity,
            Date = movementToAdd.Date,
            Reason = movementToAdd.Reason,
            UserId = movementToAdd.UserId
        };
    }

    public async Task<IReadOnlyList<MovementReadDto>> GetHistoryAsync(
        int productId,
        CancellationToken ct)
    {
        var movements = await repository.GetHistoryAsync(
            productId, ct);

        return movements.Select(m => new MovementReadDto
        {
            Id = m.Id,
            ProductId = m.ProductId,
            Type = m.Type,
            Quantity = m.Quantity,
            Date = m.Date,
            Reason = m.Reason,
            UserId = m.UserId
        }).ToList();
    }
}
