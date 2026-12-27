using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Disposito.Infrastructure.Identity;

/// <summary>
/// Issues the tokens for choosing a password, which do not last as long as the other ones
/// </summary>
public class PasswordResetTokenProvider(
    IDataProtectionProvider dataProtectionProvider,
    IOptions<PasswordResetTokenOptions> options,
    ILogger<DataProtectorTokenProvider<IdentityUser<int>>> logger
) : DataProtectorTokenProvider<IdentityUser<int>>(dataProtectionProvider, options, logger);

public class PasswordResetTokenOptions : DataProtectionTokenProviderOptions
{
    public const string ProviderName = "PasswordReset";

    public PasswordResetTokenOptions()
    {
        Name = ProviderName;
        // The emails tell for how long their link works, so they have to change along with it.
        TokenLifespan = TimeSpan.FromHours(1);
    }
}
