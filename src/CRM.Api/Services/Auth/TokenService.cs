using System.Security.Claims;
using CRM.Api.Common;
using CRM.Api.Entities;
using FastEndpoints.Security;
using Microsoft.Extensions.Options;

namespace CRM.Api.Services.Auth;

public class TokenService(IOptions<JwtOptions> jwtOptions)
{
    private readonly JwtOptions _options = jwtOptions.Value;

    public string GenerateToken(User user)
    {
        return JwtBearer.CreateToken(o =>
        {
            o.SigningKey = _options.Secret;
            o.Issuer = _options.Issuer;
            o.Audience = _options.Audience;
            o.ExpireAt = DateTime.UtcNow.AddMinutes(_options.ExpireMinutes);
            o.User.Roles.Add(user.Role.ToString());
            o.User.Claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            o.User.Claims.Add(new Claim(ClaimTypes.Email, user.Email));
            o.User.Claims.Add(new Claim(ClaimTypes.Name, user.FullName));
        });
    }
}
