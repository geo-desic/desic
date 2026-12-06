namespace Desic.Domain.Roles;

public record SystemRole(Guid Id, string Name)
{
    public Role ToEntity() => new() { Id = Id, Name = Name };
}
