namespace Desic.Infrastructure.Data.Common.Models;

public sealed class SeedResult
{
    public long Deletes { get; set; }
    public long Inserts { get; set; }
    public long ReferenceCount { get; set; }
    public long Updates { get; set; }
}
