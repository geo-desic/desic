namespace Desic.Application.Common.Interfaces;

public interface IOrderBy<T> : IOrderBy where T : struct, Enum
{
    new T Property { get; }
    object IOrderBy.Property => Property;
}

public interface IOrderBy
{
    bool Ascending { get; }
    object Property { get; }
}
