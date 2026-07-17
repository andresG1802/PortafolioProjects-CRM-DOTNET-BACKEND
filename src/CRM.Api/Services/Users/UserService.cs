using CRM.Api.Common;
using CRM.Api.Repositories.Users;
using CRM.Api.Requests.Users;
using CRM.Api.Responses.Users;

namespace CRM.Api.Services.Users;

public class UserService(IUserRepository repository)
{
    public async Task<PagedResponse<UserResponse>> ListAsync(ListUsersRequest req, CancellationToken ct)
    {
        var (items, total) = await repository.ListAsync(req.PageNumber, req.PageSize, ct);

        return new PagedResponse<UserResponse>
        {
            Items = items.Select(u => u.ToResponse()),
            TotalCount = total,
            PageNumber = req.PageNumber,
            PageSize = req.PageSize
        };
    }

    public async Task<UserResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var user = await repository.GetByIdAsync(id, ct);
        return user?.ToResponse();
    }

    public async Task<UserResponse?> UpdateRoleAsync(UpdateUserRoleRequest req, CancellationToken ct)
    {
        var user = await repository.GetByIdAsync(req.Id, ct);
        if (user is null)
        {
            return null;
        }

        user.Role = req.Role;
        await repository.SaveChangesAsync(ct);

        return user.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var user = await repository.GetByIdAsync(id, ct);
        if (user is null)
        {
            return false;
        }

        repository.Remove(user);
        await repository.SaveChangesAsync(ct);

        return true;
    }
}
