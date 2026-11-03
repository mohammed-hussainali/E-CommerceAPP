using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using ECommerce.Application.DTOs.CategoryDTOs;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;

namespace ECommerce.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IGeneralRepo<Category> _categoryRepo;
    private readonly IMapper _mapper;

    public CategoryService(IGeneralRepo<Category> categoryRepo, IMapper mapper)
    {
        _categoryRepo = categoryRepo;
        _mapper = mapper;
    }

    public async Task<ResponsDTO> AddAsync(CategoryDTO entity)
    {
        var category = _mapper.Map<Category>(entity);
        category.Id = Guid.NewGuid();
        var result = await _categoryRepo.AddAsync(category);
        return new ResponsDTO(result > 0, result > 0 ? "Category created successfully" : "Failed to create category");
    }

    public async Task<ResponsDTO> DeleteAsync(Guid id)
    {
        var result = await _categoryRepo.DeleteAsync(id);
        return new ResponsDTO(result, result ? "Category deleted successfully" : "Category not found");
    }

    public async Task<IEnumerable<GetCategoryDTO>> GetAllAsync()
    {
        var categories = await _categoryRepo.GetAllAsync();
        return _mapper.Map<IEnumerable<GetCategoryDTO>>(categories);
    }

    public async Task<GetCategoryDTO?> GetByIdAsync(Guid id)
    {
        var category = await _categoryRepo.GetByIdAsync(id);
        return _mapper.Map<GetCategoryDTO>(category);
    }

    public async Task<ResponsDTO> UpdateAsync(CategoryDTO entity)
    {
        var category = _mapper.Map<Category>(entity);
        var updated = await _categoryRepo.UpdateAsync(category);
        return new ResponsDTO(updated != null, "Category updated successfully");
    }

    public async Task<ResponsDTO> UpdateAsync(UpdateCategoryDTO entity)
    {
        var category = _mapper.Map<Category>(entity);
        var updated = await _categoryRepo.UpdateAsync(category);
        return new ResponsDTO(updated != null, "Category updated successfully");
    }
}
