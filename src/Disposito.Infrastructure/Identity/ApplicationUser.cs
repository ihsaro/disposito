using Microsoft.AspNetCore.Identity;

namespace Disposito.Infrastructure.Identity;

/// <summary>
/// Account of Identity, along with what the application adds to it
/// </summary>
public class ApplicationUser : IdentityUser<int>
{
    public bool IsAwaitingApproval { get; set; }
}
