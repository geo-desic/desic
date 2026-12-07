using Desic.Application.Common.Models;

namespace Desic.Application.Users.Create;

public sealed class CreateUserResult : CreateResult<UserModel>
{
    public Guid Version { get; set; }
}
