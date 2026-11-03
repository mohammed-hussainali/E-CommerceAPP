using System;
using System.Collections.Generic;
using ECommerce.Application.DTOs.ProductDTOs;

namespace ECommerce.Application.DTOs.CategoryDTOs;

public class GetCategoryDTO : CategoryDTO
{
    public Guid Id { get; set; }
    public ICollection<GetProductDTO>? getProducts { get; set; }
}
