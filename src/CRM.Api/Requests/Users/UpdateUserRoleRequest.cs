using CRM.Api.Entities.Enums;

namespace CRM.Api.Requests.Users;

public class UpdateUserRoleRequest
{
    public Guid Id { get; set; }
    public UserRole Role { get; set; }
}
