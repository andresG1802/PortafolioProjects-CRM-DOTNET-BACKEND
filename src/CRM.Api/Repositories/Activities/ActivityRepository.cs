using CRM.Api.Database;
using CRM.Api.Entities;
using CRM.Api.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace CRM.Api.Repositories.Activities;

public class ActivityRepository(AppDbContext db) : IActivityRepository
{
    public Task<Activity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Activities.FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<(IReadOnlyList<Activity> Items, int TotalCount)> ListAsync(
        int pageNumber,
        int pageSize,
        Guid? customerId,
        Guid? leadId,
        Guid? dealId,
        Guid? assignedToUserId,
        ActivityStatus? status,
        CancellationToken ct)
    {
        var query = db.Activities.AsNoTracking().OrderBy(a => a.DueDate).AsQueryable();

        if (customerId is not null) query = query.Where(a => a.CustomerId == customerId);
        if (leadId is not null) query = query.Where(a => a.LeadId == leadId);
        if (dealId is not null) query = query.Where(a => a.DealId == dealId);
        if (assignedToUserId is not null) query = query.Where(a => a.AssignedToUserId == assignedToUserId);
        if (status is not null) query = query.Where(a => a.Status == status);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(Activity activity, CancellationToken ct) =>
        await db.Activities.AddAsync(activity, ct);

    public void Remove(Activity activity) =>
        db.Activities.Remove(activity);

    public Task SaveChangesAsync(CancellationToken ct) =>
        db.SaveChangesAsync(ct);
}
