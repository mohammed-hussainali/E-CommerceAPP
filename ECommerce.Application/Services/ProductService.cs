using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using ECommerce.Application.DTOs.ProductDTOs;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;

namespace ECommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IGeneralRepo<Product> _productRepo;
    private readonly IMapper _mapper;

    public ProductService(IGeneralRepo<Product> productRepo, IMapper mapper)
    {
        _productRepo = productRepo;
        _mapper = mapper;
    }

    public async Task<ResponsDTO> AddAsync(ProductDTO entity)
    {
        var product = _mapper.Map<Product>(entity);
        product.Id = Guid.NewGuid();
        var result = await _productRepo.AddAsync(product);
        return new ResponsDTO(result > 0, result > 0 ? "Product created successfully" : "Failed to create product");
    }

    public async Task<ResponsDTO> DeleteAsync(Guid id)
    {
        var result = await _productRepo.DeleteAsync(id);
        return new ResponsDTO(result, result ? "Product deleted successfully" : "Product not found");
    }

    public async Task<IEnumerable<GetProductDTO>> GetAllAsync()
    {
        var products = await _productRepo.GetAllAsync();
        return _mapper.Map<IEnumerable<GetProductDTO>>(products);
    }

    public async Task<GetProductDTO?> GetByIdAsync(Guid id)
    {
        var product = await _productRepo.GetByIdAsync(id);
        return _mapper.Map<GetProductDTO>(product);
    }

    public async Task<ResponsDTO> UpdateAsync(UpdateProductDTO entity)
    {
        var product = _mapper.Map<Product>(entity);
        var updated = await _productRepo.UpdateAsync(product);
        return new ResponsDTO(updated != null, "Product updated successfully");
    }
}
