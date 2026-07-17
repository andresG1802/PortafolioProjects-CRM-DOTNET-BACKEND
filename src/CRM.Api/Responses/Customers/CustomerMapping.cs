using CRM.Api.Entities;

namespace CRM.Api.Responses.Customers;

public static class CustomerMapping
{
    public static CustomerResponse ToResponse(this Customer c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Email = c.Email,
        Phone = c.Phone,
        Company = c.Company,
        Address = c.Address,
        CreatedAt = c.CreatedAt,
        UpdatedAt = c.UpdatedAt
    };
}
