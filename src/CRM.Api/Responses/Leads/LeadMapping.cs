using CRM.Api.Entities;

namespace CRM.Api.Responses.Leads;

public static class LeadMapping
{
    public static LeadResponse ToResponse(this Lead l) => new()
    {
        Id = l.Id,
        Name = l.Name,
        Email = l.Email,
        Phone = l.Phone,
        Source = l.Source,
        Status = l.Status,
        AssignedToUserId = l.AssignedToUserId,
        CreatedAt = l.CreatedAt
    };
}
