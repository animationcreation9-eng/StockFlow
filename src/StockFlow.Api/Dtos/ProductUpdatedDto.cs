using System.ComponentModel.DataAnnotations;
using StockFlow.Application.Dtos;


namespace StockFlow.Api.Dtos;
//Update product DTO
public record ProductUpdateDto : ProductCreateDto
{
public int  ReorderLevel {get; set;} = 0;
public bool IsActive {get; set;} 
}