using Desic.Domain.Users;

namespace Desic.Application.Users;

public static class UserExtensions
{
    public static UserModel ToModel(this User source)
    {
        return new UserModel(source)
        {
            IsActive = source.IsActive,
            Username = source.Username,
            Version = source.Version,
        };
    }
}
