using System;

namespace ECommerce.Application.DTOs.ProductDTOs;

public class UpdateProductDTO : ProductDTO
{
    public Guid Id { get; set; }
}
