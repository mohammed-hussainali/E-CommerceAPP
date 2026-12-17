using ECommerce.Application.DTOs.EmployeeDtos;
using ECommerce.Application.DTOs.PaymentMethodeDtos;
using ECommerce.Application.DTOs.ResponseDTOs;
using ECommerce.Application.Interfaces.ServicesInterfaces;
using ECommerce.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentMethodeController(PaymentMethodeServic paymentMethodeServic) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ResponsDTO<IEnumerable<PaymentMethodDto>>>> GetAll()
        {
            var methods = await paymentMethodeServic.GetAll();


            return Ok(new ResponsDTO<IEnumerable<PaymentMethodDto>>(success: true, data: methods));
        }
    }
}
