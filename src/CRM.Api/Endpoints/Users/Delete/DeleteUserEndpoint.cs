using CRM.Api.Requests.Users;
using CRM.Api.Services.Users;
using FastEndpoints;

namespace CRM.Api.Endpoints.Users.Delete;

public class DeleteUserEndpoint(UserService userService) : Endpoint<DeleteUserRequest>
{
    public override void Configure()
    {
        Delete("/users/{id}");
    }

    public override async Task HandleAsync(DeleteUserRequest req, CancellationToken ct)
    {
        var deleted = await userService.DeleteAsync(req.Id, ct);
        if (!deleted)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
