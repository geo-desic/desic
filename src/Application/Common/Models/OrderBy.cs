using Desic.Application.Common.Interfaces;

namespace Desic.Application.Common.Models;

public sealed record OrderBy<T> : IOrderBy<T> where T : struct, Enum
{
    public bool Ascending { get; init; } = true;
    public T Property { get; init; }
}
