using CRM.Api.Database;
using CRM.Api.Entities;
using CRM.Api.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace CRM.Api.Repositories.Leads;

public class LeadRepository(AppDbContext db) : ILeadRepository
{
    public Task<Lead?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Leads.FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<(IReadOnlyList<Lead> Items, int TotalCount)> ListAsync(
        int pageNumber, int pageSize, LeadStatus? status, CancellationToken ct)
    {
        var query = db.Leads.AsNoTracking().OrderByDescending(l => l.CreatedAt).AsQueryable();

        if (status is not null)
        {
            query = query.Where(l => l.Status == status);
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(Lead lead, CancellationToken ct) =>
        await db.Leads.AddAsync(lead, ct);

    public void Remove(Lead lead) =>
        db.Leads.Remove(lead);

    public Task SaveChangesAsync(CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
