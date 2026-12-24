using Disposito.Contract.Users;
using Disposito.Domain.Architecture.Identity;

namespace Disposito.Application.Mappers;

public static class UserMappers
{
    extension(UserAccount src)
    {
        public UserResponse ToUserResponse()
        {
            return new UserResponse(
                EmailAddress: src.EmailAddress,
                Roles: src.Roles,
                UserId: src.UserId
            );
        }
    }
}
