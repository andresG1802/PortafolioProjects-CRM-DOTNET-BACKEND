using CRM.Api.Requests.Auth;
using CRM.Api.Responses.Auth;
using CRM.Api.Services.Auth;
using FastEndpoints;

namespace CRM.Api.Endpoints.Auth.Register;

public class RegisterEndpoint(AuthService authService) : Endpoint<RegisterRequest, AuthResponse>
{
    public override void Configure()
    {
        Post("/auth/register");
        AllowAnonymous();
    }

    public override async Task HandleAsync(RegisterRequest req, CancellationToken ct)
    {
        var response = await authService.RegisterAsync(req, ct);
        if (response is null)
        {
            AddError(r => r.Email, "Email is already registered.");
            ThrowIfAnyErrors();
        }

        await Send.OkAsync(response!, ct);
    }
}
