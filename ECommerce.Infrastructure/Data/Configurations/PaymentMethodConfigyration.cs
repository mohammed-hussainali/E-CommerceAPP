using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Data.Configurations;

public class PaymentMethodConfigyration : IEntityTypeConfiguration<PaymentMethod>
{
    public void Configure(EntityTypeBuilder<PaymentMethod> builder)

    {
        List<PaymentMethod> paymentMethodsData = new List<PaymentMethod>
        {
            new PaymentMethod
            {
                Id=Guid.Parse("56ca4d9d-8d2b-41af-acb3-f7e06b2f6e22"),
                Name = "Cash"
            },new PaymentMethod
            {
                Id=Guid.Parse("caf44a11-c78a-450e-af3d-3965146f8918"),
                Name = "Visa Card"
            }


        };
        builder.HasData(paymentMethodsData);


    }
}
