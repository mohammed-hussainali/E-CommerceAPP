using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class PaymentRepo(AppDbContext _context) : IPaymentRepo
{
    public async Task<IEnumerable<PaymentMethod>> GetAll()
    {
        return await _context.PaymentMethods.AsNoTracking().ToListAsync();
    }
}
