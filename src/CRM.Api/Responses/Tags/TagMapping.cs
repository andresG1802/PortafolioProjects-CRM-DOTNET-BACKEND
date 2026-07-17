using CRM.Api.Entities;

namespace CRM.Api.Responses.Tags;

public static class TagMapping
{
    public static TagResponse ToResponse(this Tag t) => new()
    {
        Id = t.Id,
        Name = t.Name,
        Color = t.Color
    };
}
