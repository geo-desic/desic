namespace Desic.Application.Common.Interfaces;

public interface IPagination
{
    int Count { get; }
    bool IncludeTotalCount { get; }
    int StartIndex { get; }
}
