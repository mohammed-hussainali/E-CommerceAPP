using AutoMapper;
using ECommerce.Application.DTOs.PaymentMethodeDtos;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.ServicesInterfaces;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public class PaymentMethodeServic(IPaymentRepo _repo, IMapper mapper) : IPaymentMethode
{
    public async Task<IEnumerable<PaymentMethodDto>> GetAll()
    {

        //return FromModels( await _repo.GetAll());

        var methods =await _repo.GetAll();

        if (!methods.Any())
            return [];


        return mapper.Map<IEnumerable<PaymentMethodDto>>(methods);



    }

    private static PaymentMethodDto FromModel(PaymentMethod paymentMethod)
    {

        ArgumentNullException.ThrowIfNull(paymentMethod);
        var res = new PaymentMethodDto
        {
            Id = paymentMethod.Id,
            Name = paymentMethod.Name
        };

        return res;
    }
    private static  IEnumerable<PaymentMethodDto> FromModels(IEnumerable<PaymentMethod> paymentMethods)
    {
        ArgumentNullException.ThrowIfNull(paymentMethods);

        return  paymentMethods.Select(FromModel);
    }


}
