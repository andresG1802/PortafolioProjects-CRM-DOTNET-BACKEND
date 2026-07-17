using CRM.Api.Requests.Users;
using CRM.Api.Responses.Users;
using CRM.Api.Services.Users;
using FastEndpoints;

namespace CRM.Api.Endpoints.Users.GetById;

public class GetUserEndpoint(UserService userService) : Endpoint<GetUserRequest, UserResponse>
{
    public override void Configure()
    {
        Get("/users/{id}");
    }

    public override async Task HandleAsync(GetUserRequest req, CancellationToken ct)
    {
        var response = await userService.GetByIdAsync(req.Id, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
