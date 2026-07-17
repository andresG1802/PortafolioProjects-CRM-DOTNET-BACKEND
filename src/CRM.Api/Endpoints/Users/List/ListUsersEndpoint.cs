using CRM.Api.Common;
using CRM.Api.Requests.Users;
using CRM.Api.Responses.Users;
using CRM.Api.Services.Users;
using FastEndpoints;

namespace CRM.Api.Endpoints.Users.List;

public class ListUsersEndpoint(UserService userService) : Endpoint<ListUsersRequest, PagedResponse<UserResponse>>
{
    public override void Configure()
    {
        Get("/users");
    }

    public override async Task HandleAsync(ListUsersRequest req, CancellationToken ct)
    {
        var response = await userService.ListAsync(req, ct);
        await Send.OkAsync(response, ct);
    }
}
