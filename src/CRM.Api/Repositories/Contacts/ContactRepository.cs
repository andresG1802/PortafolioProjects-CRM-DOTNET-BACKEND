using CRM.Api.Database;
using CRM.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRM.Api.Repositories.Contacts;

public class ContactRepository(AppDbContext db) : IContactRepository
{
    public Task<Contact?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Contacts.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<(IReadOnlyList<Contact> Items, int TotalCount)> ListAsync(
        int pageNumber, int pageSize, Guid? customerId, CancellationToken ct)
    {
        var query = db.Contacts.AsNoTracking().OrderBy(c => c.LastName).AsQueryable();

        if (customerId is not null)
        {
            query = query.Where(c => c.CustomerId == customerId);
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(Contact contact, CancellationToken ct) =>
        await db.Contacts.AddAsync(contact, ct);

    public void Remove(Contact contact) =>
        db.Contacts.Remove(contact);

    public Task SaveChangesAsync(CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
