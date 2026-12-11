using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ECommerce.Application.DTOs.CategoryDTOs;
using ECommerce.Application.DTOs.ResponseDTOs;

namespace ECommerce.Application.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<GetCategoryDTO>> GetAllAsync();
    Task<GetCategoryDTO?> GetByIdAsync(Guid id);
    Task<ResponsDTO> AddAsync(CategoryDTO entity);
    Task<ResponsDTO> UpdateAsync(CategoryDTO entity);
    Task<ResponsDTO> UpdateAsync(UpdateCategoryDTO entity);
    Task<ResponsDTO> DeleteAsync(Guid id);
}
