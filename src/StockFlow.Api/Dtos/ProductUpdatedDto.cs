using System.ComponentModel.DataAnnotations;


namespace StockFlow.Api.Dtos;
//Update product DTO
public record ProductUpdateDto : ProductCreateDto
{
public int  ReorderLevel {get; set;} = 0;
public bool IsActive {get; set;} 
}