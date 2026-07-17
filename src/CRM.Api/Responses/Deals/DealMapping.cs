using CRM.Api.Entities;

namespace CRM.Api.Responses.Deals;

public static class DealMapping
{
    public static DealResponse ToResponse(this Deal d) => new()
    {
        Id = d.Id,
        Title = d.Title,
        CustomerId = d.CustomerId,
        Value = d.Value,
        Stage = d.Stage,
        ExpectedCloseDate = d.ExpectedCloseDate,
        AssignedToUserId = d.AssignedToUserId,
        CreatedAt = d.CreatedAt
    };
}
