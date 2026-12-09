using Desic.Application.Common.Models;

namespace Desic.Application.Users;

public class UserView : BaseModel
{
    public required DateTime CreatedOn { get; set; }
    public required bool IsActive { get; set; }
    public required string Username { get; set; }
}
