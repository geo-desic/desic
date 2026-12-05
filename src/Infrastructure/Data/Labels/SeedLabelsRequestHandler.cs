using Desic.Application.Common;
using Desic.Application.Common.Infrastructure;
using Desic.Domain.Common.Extensions;
using Desic.Domain.Labels;
using DispatchR.Abstractions.Send;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Desic.Infrastructure.Data.Labels;

public sealed class SeedLabelsRequestHandler(ApplicationDbContext context, ILogger<SeedLabelsRequestHandler> logger, TimeProvider timeProvider) : IRequestHandler<SeedLabelsRequest, Task<SeedLabelsResult>>
{
    private readonly ApplicationDbContext _context = context;
    private readonly ILogger<SeedLabelsRequestHandler> _logger = logger;
    private readonly TimeProvider _timeProvider = timeProvider;

    private const int LogEventId = LogEvents.SeedLabels;

    public async Task<SeedLabelsResult> Handle(SeedLabelsRequest request, CancellationToken cancellationToken)
    {
        var result = new SeedLabelsResult();
        var dbSet = _context.Labels;
        var query = dbSet.IgnoreSoftDeleteFilter(); // soft deleted rows are included since they still exist (and occupy keys)
        var tableName = nameof(_context.Labels);

        var any = await query.AnyAsync(cancellationToken);
        if (any && request?.Method != SeedApplicationDatabaseMethod.Full)
        {
            _logger.LogDebug(LogEventId, "Skipping {TableName} as it already has records", tableName);
            return result;
        }

        var items = SystemLabels.AllAsEntities().ToList();
        result.ReferenceCount = items.Count;
        if (!any) // fast method
        {
            await dbSet.AddRangeAsync(items, cancellationToken);
            result.Inserts = await _context.SaveChangesAsync(cancellationToken);
        }
        else // full method
        {
            var itemsToAdd = new List<Label>();
            var ids = items.Select(x => x.Id).ToList();
            var existingById = await query.AsTracking().Where(x => ids.Contains(x.Id)).ToDictionaryAsync(x => x.Id, cancellationToken); // single query
            foreach (var item in items)
            {
                if (!existingById.TryGetValue(item.Id, out var existing)) // inserts
                {
                    itemsToAdd.Add(item);
                    ++result.Inserts;
                }
                else // updates
                {
                    if (existing.Name != item.Name) // so result.Updates will accurately reflect if an update occurred
                    {
                        existing.Name = item.Name;
                        existing.SetNotDeletedAndModifiedBy(request.By, on: _timeProvider.GetUtcNow().UtcDateTime);
                        ++result.Updates;
                    }
                }
            }
            await dbSet.AddRangeAsync(itemsToAdd, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            // no deletes
        }
        _context.ChangeTracker.Clear(); // no reason to track entities after the changes have been saved

        _logger.LogInformation(LogEventId, "Seeded {TableName}: reference count = {CountReference}, inserts = {CountInserts}, updates = {CountUpdates}, deletes = {CountDeletes}", tableName, result.ReferenceCount, result.Inserts, result.Updates, result.Deletes);
        return result;
    }
}
