using ECommerce.Application.DTOs.PaymentMethodeDtos;

namespace ECommerce.Application.Interfaces.ServicesInterfaces;

public interface IPaymentMethode
{
    Task<IEnumerable<PaymentMethodDto>> GetAll();
}
