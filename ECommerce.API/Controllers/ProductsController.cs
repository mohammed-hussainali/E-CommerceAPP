using ECommerce.Application.DTOs.ProductDTOs;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Products")]
public class ProductsController(IProductService _productService) : ControllerBase
{
    // private readonly IProductService _productService;

    // public ProductsController(IProductService productService)
    // {
    //     _productService = productService;
    // }

    [HttpGet]
    [ProducesResponseType<IEnumerable<GetProductDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Get all products")]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productService.GetAllAsync();
        if (products is null || !products.Any())
            return NotFound();

        return Ok(products);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<GetProductDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Get a product by ID")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product is null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost]
    [ProducesResponseType<ResponsDTO>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Create a product")]
    public async Task<IActionResult> Create([FromBody] ProductDTO dto)
    {
        var (response, productId) = await _productService.AddAsync(dto);
        if (!response.Success)
            return BadRequest(response);

        return CreatedAtAction(nameof(GetById), new { id = productId }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Update a product by ID")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDTO dto)
    {
        dto.Id = id;
        var result = await _productService.UpdateAsync(dto);
        if (!result.Success)
            return BadRequest(result);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType<ResponsDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Delete a product by ID")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _productService.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }
}
