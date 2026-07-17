using CRM.Api.Entities;
using CRM.Api.Repositories.Users;
using CRM.Api.Requests.Auth;
using CRM.Api.Responses.Auth;

namespace CRM.Api.Services.Auth;

public class AuthService(IUserRepository userRepository, TokenService tokenService)
{
    public async Task<AuthResponse?> RegisterAsync(RegisterRequest req, CancellationToken ct)
    {
        var existing = await userRepository.GetByEmailAsync(req.Email, ct);
        if (existing is not null)
        {
            return null;
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = req.Email,
            FullName = req.FullName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            CreatedAt = DateTime.UtcNow
        };

        await userRepository.AddAsync(user, ct);
        await userRepository.SaveChangesAsync(ct);

        return new AuthResponse
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Token = tokenService.GenerateToken(user)
        };
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest req, CancellationToken ct)
    {
        var user = await userRepository.GetByEmailAsync(req.Email, ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        {
            return null;
        }

        return new AuthResponse
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Token = tokenService.GenerateToken(user)
        };
    }
}
