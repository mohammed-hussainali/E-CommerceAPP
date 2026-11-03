using System;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.ProductDTOs;

public class ProductDTO
{
    [Required]
    public string? Name { get; set; }

    [Required]
    public string? Description { get; set; }

    [Required]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }
    public string? ProductImage { get; set; }
    [Required]
    public Guid CategoryId { get; set; }
}
