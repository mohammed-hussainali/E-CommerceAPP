using System;
using ECommerce.Application.DTOs.CategoryDTOs;

namespace ECommerce.Application.DTOs.ProductDTOs;

public class GetProductDTO : ProductDTO
{
    public Guid Id { get; set; }
    public GetCategoryDTO? Category { get; set; }
}
