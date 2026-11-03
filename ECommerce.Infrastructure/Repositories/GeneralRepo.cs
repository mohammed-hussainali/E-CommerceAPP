using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Data.Contexts;
using ECommerce.Application.Exceptions;

namespace ECommerce.Infrastructure.Repositories;

public class GeneralRepo<T> : IGeneralRepo<T> where T : class
{
    private readonly AppDbContext _context;

    public GeneralRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        return await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        if (entity is null)
        {
            throw new ItemNotFoundEx($"Item with ID {id} not found");
        }
        _context.Set<T>().Remove(entity);
        return (await _context.SaveChangesAsync()) > 0;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _context.Set<T>().AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        if (entity is null)
        {
            throw new ItemNotFoundEx($"Item with ID {id} not found");
        }
        return entity;
    }

    public async Task<T> UpdateAsync(T entity)
    {
        var idProp = entity.GetType().GetProperty("Id");
        var idValue = idProp?.GetValue(entity);

        var existingEntity = idValue != null ? await _context.Set<T>().FindAsync(idValue) : null;
        if (existingEntity is null)
        {
            throw new ItemNotFoundEx($"Item with ID {idValue} not found");
        }
        _context.Entry(existingEntity).CurrentValues.SetValues(entity);
        await _context.SaveChangesAsync();
        return existingEntity;
    }
}
