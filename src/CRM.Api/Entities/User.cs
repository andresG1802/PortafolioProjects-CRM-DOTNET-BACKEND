using CRM.Api.Entities.Enums;

namespace CRM.Api.Entities;

public class User
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string FullName { get; set; }
    public UserRole Role { get; set; } = UserRole.SalesRep;
    public DateTime CreatedAt { get; set; }
}
