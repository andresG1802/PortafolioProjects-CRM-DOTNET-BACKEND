using CRM.Api.Common;
using CRM.Api.Entities;
using CRM.Api.Repositories.Activities;
using CRM.Api.Requests.Activities;
using CRM.Api.Responses.Activities;

namespace CRM.Api.Services.Activities;

public class ActivityService(IActivityRepository repository)
{
    public async Task<PagedResponse<ActivityResponse>> ListAsync(ListActivitiesRequest req, CancellationToken ct)
    {
        var (items, total) = await repository.ListAsync(
            req.PageNumber, req.PageSize, req.CustomerId, req.LeadId, req.DealId, req.AssignedToUserId, req.Status, ct);

        return new PagedResponse<ActivityResponse>
        {
            Items = items.Select(a => a.ToResponse()),
            TotalCount = total,
            PageNumber = req.PageNumber,
            PageSize = req.PageSize
        };
    }

    public async Task<ActivityResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var activity = await repository.GetByIdAsync(id, ct);
        return activity?.ToResponse();
    }

    public async Task<ActivityResponse> CreateAsync(CreateActivityRequest req, CancellationToken ct)
    {
        var activity = new Activity
        {
            Id = Guid.NewGuid(),
            Title = req.Title,
            Description = req.Description,
            Type = req.Type,
            DueDate = req.DueDate,
            CustomerId = req.CustomerId,
            LeadId = req.LeadId,
            DealId = req.DealId,
            AssignedToUserId = req.AssignedToUserId,
            CreatedAt = DateTime.UtcNow
        };

        await repository.AddAsync(activity, ct);
        await repository.SaveChangesAsync(ct);

        return activity.ToResponse();
    }

    public async Task<ActivityResponse?> UpdateAsync(UpdateActivityRequest req, CancellationToken ct)
    {
        var activity = await repository.GetByIdAsync(req.Id, ct);
        if (activity is null)
        {
            return null;
        }

        activity.Title = req.Title;
        activity.Description = req.Description;
        activity.Type = req.Type;
        activity.Status = req.Status;
        activity.DueDate = req.DueDate;
        activity.AssignedToUserId = req.AssignedToUserId;

        await repository.SaveChangesAsync(ct);

        return activity.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var activity = await repository.GetByIdAsync(id, ct);
        if (activity is null)
        {
            return false;
        }

        repository.Remove(activity);
        await repository.SaveChangesAsync(ct);

        return true;
    }
}
