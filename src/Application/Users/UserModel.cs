using Desic.Application.Common.Models;
using Desic.Domain.Common.Entities;

namespace Desic.Application.Users;

public class UserModel : SoftDeletableModel
{
    public UserModel() : base() { }
    public UserModel(SoftDeletableEntity entity) : base(entity) { }
    public required string Username { get; set; }
}
