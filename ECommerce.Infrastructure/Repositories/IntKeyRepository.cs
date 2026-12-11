using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class IntKeyRepository<TEntity>(AppDbContext context) : IIntKeyRepository<TEntity>
    where TEntity : class
{
    public async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        return await context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(int id)
    {
        return await context.Set<TEntity>().FindAsync(id);
    }

    public async Task<int> AddAsync(TEntity entity)
    {
        context.Set<TEntity>().Add(entity);
        return await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TEntity entity)
    {
        if (context.Entry(entity).State == EntityState.Detached)
            context.Set<TEntity>().Update(entity);

        await context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is null)
            return false;

        context.Set<TEntity>().Remove(entity);
        return await context.SaveChangesAsync() > 0;
    }
}
