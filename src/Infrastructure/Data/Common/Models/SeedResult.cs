namespace Desic.Infrastructure.Data.Common.Models;

public sealed class SeedResult
{
    public long Deletes { get; set; } = 0;
    public long Inserts { get; set; } = 0L;
    public long ReferenceCount { get; set; } = 0;
    public long Updates { get; set; } = 0L;
}
