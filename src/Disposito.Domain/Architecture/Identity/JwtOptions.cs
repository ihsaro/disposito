namespace Disposito.Domain.Architecture.Identity;

public class JwtOptions
{
    public const string Section = "Jwt";

    public TimeSpan AccessTokenLifetime { get; set; }
    public string Audience { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string SigningKey { get; set; } = string.Empty;
}
