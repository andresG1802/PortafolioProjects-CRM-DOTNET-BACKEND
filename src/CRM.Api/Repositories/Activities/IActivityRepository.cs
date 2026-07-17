using CRM.Api.Entities;
using CRM.Api.Entities.Enums;

namespace CRM.Api.Repositories.Activities;

public interface IActivityRepository
{
    Task<Activity?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<(IReadOnlyList<Activity> Items, int TotalCount)> ListAsync(
        int pageNumber,
        int pageSize,
        Guid? customerId,
        Guid? leadId,
        Guid? dealId,
        Guid? assignedToUserId,
        ActivityStatus? status,
        CancellationToken ct);

    Task AddAsync(Activity activity, CancellationToken ct);
    void Remove(Activity activity);
    Task SaveChangesAsync(CancellationToken ct);
}
