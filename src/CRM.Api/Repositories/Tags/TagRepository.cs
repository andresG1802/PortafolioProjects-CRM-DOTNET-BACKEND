using CRM.Api.Database;
using CRM.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRM.Api.Repositories.Tags;

public class TagRepository(AppDbContext db) : ITagRepository
{
    public Task<Tag?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Tags.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<Tag>> ListAsync(CancellationToken ct) =>
        await db.Tags.AsNoTracking().OrderBy(t => t.Name).ToListAsync(ct);

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct) =>
        db.Tags.AnyAsync(t => t.Name == name, ct);

    public async Task AddAsync(Tag tag, CancellationToken ct) =>
        await db.Tags.AddAsync(tag, ct);

    public void Remove(Tag tag) =>
        db.Tags.Remove(tag);

    public async Task<IReadOnlyList<Tag>> ListByCustomerAsync(Guid customerId, CancellationToken ct) =>
        await db.CustomerTags
            .Where(ct2 => ct2.CustomerId == customerId)
            .Select(ct2 => ct2.Tag!)
            .OrderBy(t => t.Name)
            .ToListAsync(ct);

    public Task<bool> IsAssignedAsync(Guid customerId, Guid tagId, CancellationToken ct) =>
        db.CustomerTags.AnyAsync(ct2 => ct2.CustomerId == customerId && ct2.TagId == tagId, ct);

    public async Task AssignToCustomerAsync(Guid customerId, Guid tagId, CancellationToken ct) =>
        await db.CustomerTags.AddAsync(new CustomerTag { CustomerId = customerId, TagId = tagId }, ct);

    public async Task<bool> RemoveFromCustomerAsync(Guid customerId, Guid tagId, CancellationToken ct)
    {
        var link = await db.CustomerTags.FirstOrDefaultAsync(
            ct2 => ct2.CustomerId == customerId && ct2.TagId == tagId, ct);

        if (link is null)
        {
            return false;
        }

        db.CustomerTags.Remove(link);
        return true;
    }

    public Task SaveChangesAsync(CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
