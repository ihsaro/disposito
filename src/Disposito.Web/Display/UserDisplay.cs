using Disposito.SharedKernel.Contracts.Users;
using Disposito.Web.Authentication;

namespace Disposito.Web.Display;

public static class UserDisplay
{
    extension(UserResponse src)
    {
        public bool IsAdmin => src.Roles.Contains(Roles.Admin);
    }
}
