using CRM.Api.Entities;

namespace CRM.Api.Responses.Activities;

public static class ActivityMapping
{
    public static ActivityResponse ToResponse(this Activity a) => new()
    {
        Id = a.Id,
        Title = a.Title,
        Description = a.Description,
        Type = a.Type,
        Status = a.Status,
        DueDate = a.DueDate,
        CustomerId = a.CustomerId,
        LeadId = a.LeadId,
        DealId = a.DealId,
        AssignedToUserId = a.AssignedToUserId,
        CreatedAt = a.CreatedAt
    };
}
