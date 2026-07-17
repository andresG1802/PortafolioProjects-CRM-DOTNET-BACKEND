using CRM.Api.Requests.Auth;
using CRM.Api.Responses.Auth;
using CRM.Api.Services.Auth;
using FastEndpoints;

namespace CRM.Api.Endpoints.Auth.Login;

public class LoginEndpoint(AuthService authService) : Endpoint<LoginRequest, AuthResponse>
{
    public override void Configure()
    {
        Post("/auth/login");
        AllowAnonymous();
    }

    public override async Task HandleAsync(LoginRequest req, CancellationToken ct)
    {
        var response = await authService.LoginAsync(req, ct);
        if (response is null)
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
