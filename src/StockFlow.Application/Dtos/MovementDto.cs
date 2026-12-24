using System.ComponentModel.DataAnnotations;
using StockFlow.Domain.Entities;

namespace StockFlow.Application.Dtos;

public sealed record MovementReadDto(
    int Id,
    int ProductId,
    MovementType Type,
    int Quantity,
    DateTime Date,
    string? Reason,
    int? UserId);

public sealed record MovementResultDto(int Quantity);

public record MovementCreateDto
{
    [EnumDataType(typeof(MovementType))]
    public MovementType Type { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }
}