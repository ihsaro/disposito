using Disposito.Domain.Architecture.Identity;
using Disposito.SharedKernel.Contracts.Users;

namespace Disposito.Application.Mappers;

public static class UserMappers
{
    extension(UserAccount src)
    {
        public UserResponse ToUserResponse()
        {
            return new UserResponse(
                EmailAddress: src.EmailAddress,
                IsAwaitingApproval: src.IsAwaitingApproval,
                IsEmailConfirmed: src.IsEmailConfirmed,
                Roles: src.Roles,
                UserId: src.UserId
            );
        }
    }
}
