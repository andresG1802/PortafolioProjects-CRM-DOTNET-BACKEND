using CRM.Api.Entities;

namespace CRM.Api.Responses.Contacts;

public static class ContactMapping
{
    public static ContactResponse ToResponse(this Contact c) => new()
    {
        Id = c.Id,
        CustomerId = c.CustomerId,
        FirstName = c.FirstName,
        LastName = c.LastName,
        Email = c.Email,
        Phone = c.Phone,
        Position = c.Position
    };
}
