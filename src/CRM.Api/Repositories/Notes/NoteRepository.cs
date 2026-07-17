using CRM.Api.Database;
using CRM.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRM.Api.Repositories.Notes;

public class NoteRepository(AppDbContext db) : INoteRepository
{
    public Task<Note?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Notes.FirstOrDefaultAsync(n => n.Id == id, ct);

    public async Task<(IReadOnlyList<Note> Items, int TotalCount)> ListAsync(
        int pageNumber, int pageSize, Guid? customerId, Guid? leadId, Guid? dealId, CancellationToken ct)
    {
        var query = db.Notes.AsNoTracking().OrderByDescending(n => n.CreatedAt).AsQueryable();

        if (customerId is not null) query = query.Where(n => n.CustomerId == customerId);
        if (leadId is not null) query = query.Where(n => n.LeadId == leadId);
        if (dealId is not null) query = query.Where(n => n.DealId == dealId);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(Note note, CancellationToken ct) =>
        await db.Notes.AddAsync(note, ct);

    public void Remove(Note note) =>
        db.Notes.Remove(note);

    public Task SaveChangesAsync(CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
