using CRM.Api.Requests.Users;
using CRM.Api.Responses.Users;
using CRM.Api.Services.Users;
using FastEndpoints;

namespace CRM.Api.Endpoints.Users.UpdateRole;

public class UpdateUserRoleEndpoint(UserService userService) : Endpoint<UpdateUserRoleRequest, UserResponse>
{
    public override void Configure()
    {
        Put("/users/{id}/role");
    }

    public override async Task HandleAsync(UpdateUserRoleRequest req, CancellationToken ct)
    {
        var response = await userService.UpdateRoleAsync(req, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
