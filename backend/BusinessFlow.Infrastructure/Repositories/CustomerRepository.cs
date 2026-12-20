
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Domain.Entities;
using BusinessFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessFlow.Infrastructure.Repositories;

public sealed class CustomerRepository(
    BusinessFlowDbContext dbContext) : ICustomerRepository
{
    public async Task AddAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Customers.AddAsync(
            customer,
            cancellationToken);
    }

    public Task<Customer?> GetByIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Customers
            .FirstOrDefaultAsync(
                customer => customer.Id == customerId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Customer>> GetAllAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        return await dbContext.Customers
            .AsNoTracking()
            .OrderBy(customer => customer.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
