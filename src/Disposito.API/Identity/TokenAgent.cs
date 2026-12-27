using System.Security.Claims;
using System.Text;
using Disposito.Domain.Architecture.Identity;
using Disposito.Domain.Architecture.Identity.Interfaces;
using Disposito.Domain.Constants;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Disposito.API.Identity;

public class TokenAgent(IOptions<JwtOptions> jwtOptions) : ITokenAgent
{
    public string CreateAccessToken(AuthenticatedUser user)
    {
        var options = jwtOptions.Value;

        // One claim per role, which the token holds as an array when the user has several.
        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new(JwtRegisteredClaimNames.Email, user.EmailAddress),
            new(Claims.SessionStamp, user.SessionStamp),
            .. user.Roles.Select(role => new Claim(Claims.Role, role)),
        ];

        var descriptor = new SecurityTokenDescriptor
        {
            Audience = options.Audience,
            Expires = DateTime.UtcNow.Add(options.AccessTokenLifetime),
            Issuer = options.Issuer,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)),
                SecurityAlgorithms.HmacSha256
            ),
            Subject = new ClaimsIdentity(claims),
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
