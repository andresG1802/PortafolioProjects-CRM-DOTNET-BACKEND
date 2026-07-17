using CRM.Api.Database;
using CRM.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRM.Api.Repositories.Deals;

public class DealRepository(AppDbContext db) : IDealRepository
{
    public Task<Deal?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Deals.FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<(IReadOnlyList<Deal> Items, int TotalCount)> ListAsync(
        int pageNumber, int pageSize, Guid? customerId, CancellationToken ct)
    {
        var query = db.Deals.AsNoTracking().OrderByDescending(d => d.CreatedAt).AsQueryable();

        if (customerId is not null)
        {
            query = query.Where(d => d.CustomerId == customerId);
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(Deal deal, CancellationToken ct) =>
        await db.Deals.AddAsync(deal, ct);

    public void Remove(Deal deal) =>
        db.Deals.Remove(deal);

    public Task SaveChangesAsync(CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
