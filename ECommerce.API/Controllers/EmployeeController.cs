using System.ComponentModel.DataAnnotations;
using ECommerce.Application.DTOs.EmployeeDtos;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.Interfaces.ServicesInterfaces;
using ECommerce.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleConstants.AdminRole)]
[Tags("Employees")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public class EmployeeController(IEmployeeServices employeeServices) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get all employees")]
    [ProducesResponseType<ResponsDTO<IEnumerable<EmployeeResponce>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ResponsDTO<IEnumerable<EmployeeResponce>>>> GetAll()
    {
        var employees = await employeeServices.GetAll();
        return Ok(new ResponsDTO<IEnumerable<EmployeeResponce>>(success: true, data: employees));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get an employee by ID")]
    [ProducesResponseType<ResponsDTO<EmployeeResponce>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResponsDTO<EmployeeResponce>>> GetById(int id)
    {
        var employee = await employeeServices.GetByID(id);
        return Ok(new ResponsDTO<EmployeeResponce>(success: true, data: employee));
    }

    [HttpPost]
    [EndpointSummary("Create an employee and their sign-in account")]
    [ProducesResponseType<ResponsDTO>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResponsDTO>> Create([FromBody] CreateEmployeeRequest request)
    {
        var result = await employeeServices.CreateAsync(request, request.Password);
        if (!result.Success)
            return BadRequest(result);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Update an employee by ID")]
    [ProducesResponseType<ResponsDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResponsDTO>> Update(int id, [FromBody] UpdateEmployeeDto request)
    {
        var result = await employeeServices.UpdateAsync(id, request);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete an employee record by ID")]
    [ProducesResponseType<ResponsDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType<ResponsDTO>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResponsDTO>> Delete(int id)
    {
        var result = await employeeServices.DeleteAsync(id);
        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    public sealed class CreateEmployeeRequest : CreateEmployeeDto
    {
        [Required]
        public required string Password { get; init; }
    }
}
