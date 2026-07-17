using CRM.Api.Database;
using CRM.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRM.Api.Repositories.Customers;

public class CustomerRepository(AppDbContext db) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<(IReadOnlyList<Customer> Items, int TotalCount)> ListAsync(
        int pageNumber, int pageSize, string? search, CancellationToken ct)
    {
        var query = db.Customers.AsNoTracking().OrderBy(c => c.Name).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = $"%{search}%";
            query = query.Where(c => EF.Functions.ILike(c.Name, term) ||
                                      (c.Company != null && EF.Functions.ILike(c.Company, term)));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct) =>
        db.Customers.AnyAsync(c => c.Id == id, ct);

    public async Task AddAsync(Customer customer, CancellationToken ct) =>
        await db.Customers.AddAsync(customer, ct);

    public void Remove(Customer customer) =>
        db.Customers.Remove(customer);

    public Task SaveChangesAsync(CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
