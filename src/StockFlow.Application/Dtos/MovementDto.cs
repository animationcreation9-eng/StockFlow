using System.ComponentModel.DataAnnotations;
using StockFlow.Domain.Entities;

namespace StockFlow.Application.Dtos;

public record MovementReadDto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public MovementType Type { get; set; }

    public int Quantity { get; set; }

    public DateTime Date { get; set; }
    public string? Reason { get; set; }
    public int? UserId { get; set; }
}
public record MovementResultDto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public MovementType Type { get; set; }

    public int Quantity { get; set; }

    public DateTime Date { get; set; }
    public string? Reason { get; set; }
    public int? UserId { get; set; }

}
public record MovementCreateDto
{
    [Required]
    public MovementType Type { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [MaxLength(250)]
    public string? Reason { get; set; }
}