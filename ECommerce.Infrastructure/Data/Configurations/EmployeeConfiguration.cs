using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Data.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasOne<AppUser>()
            .WithOne()
            .HasForeignKey<Employee>(employee => employee.UserId);

        builder.Property(employee => employee.Salary).HasPrecision(18, 2);
    }
}
