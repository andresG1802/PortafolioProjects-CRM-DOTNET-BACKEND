using CRM.Api.Entities;

namespace CRM.Api.Responses.Notes;

public static class NoteMapping
{
    public static NoteResponse ToResponse(this Note n) => new()
    {
        Id = n.Id,
        Content = n.Content,
        CustomerId = n.CustomerId,
        LeadId = n.LeadId,
        DealId = n.DealId,
        CreatedByUserId = n.CreatedByUserId,
        CreatedAt = n.CreatedAt
    };
}
