using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ECommerce.Application.DTOs.ProductDTOs;
using ECommerce.Application.DTOs.ResponseDTOs;

namespace ECommerce.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<GetProductDTO>> GetAllAsync();
    Task<GetProductDTO?> GetByIdAsync(Guid id);
    Task<(ResponsDTO Response, Guid? ProductId)> AddAsync(ProductDTO entity);
    Task<ResponsDTO> UpdateAsync(UpdateProductDTO entity);
    Task<ResponsDTO> DeleteAsync(Guid id);
}
