using CRM.Api.Entities.Enums;

namespace CRM.Api.Responses.Users;

public class UserResponse
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public required string FullName { get; set; }
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; }
}
