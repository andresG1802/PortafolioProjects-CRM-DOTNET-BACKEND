namespace CRM.Api.Responses.Auth;

public class AuthResponse
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public required string FullName { get; set; }
    public required string Token { get; set; }
}
