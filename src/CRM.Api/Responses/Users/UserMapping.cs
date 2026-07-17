using CRM.Api.Entities;

namespace CRM.Api.Responses.Users;

public static class UserMapping
{
    public static UserResponse ToResponse(this User u) => new()
    {
        Id = u.Id,
        Email = u.Email,
        FullName = u.FullName,
        Role = u.Role,
        CreatedAt = u.CreatedAt
    };
}
