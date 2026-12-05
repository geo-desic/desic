using Desic.Application.Common;
using Desic.Application.Common.Infrastructure;
using Desic.Domain.Common.Extensions;
using Desic.Domain.Iso3166Countries;
using DispatchR;
using DispatchR.Abstractions.Send;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Desic.Infrastructure.Data.Iso3166Countries;

public sealed class SeedIso3166CountriesRequestHandler(ApplicationDbContext context, ILogger<SeedIso3166CountriesRequestHandler> logger, IMediator mediator, TimeProvider timeProvider) : IRequestHandler<SeedIso3166CountriesRequest, Task<SeedIso3166CountriesResult>>
{
    private int _batchNumber = 0;
    private readonly ApplicationDbContext _context = context;
    private readonly ILogger<SeedIso3166CountriesRequestHandler> _logger = logger;
    private readonly IMediator _mediator = mediator;
    private readonly TimeProvider _timeProvider = timeProvider;

    private const int DefaultBatchSize = 50;
    private const int LogEventId = LogEvents.SeedIso3166Countries;
    internal static readonly string CsvResourceName = $"{typeof(Iso3166CountriesResourceStreamRequest).Namespace}.iso-3166-countries.csv";

    public async Task<SeedIso3166CountriesResult> Handle(SeedIso3166CountriesRequest request, CancellationToken cancellationToken)
    {
        var result = new SeedIso3166CountriesResult();
        _batchNumber = 0;
        request.BatchSize ??= DefaultBatchSize;

        _context.ChangeTracker.Clear(); // the ChangeTracker does not work properly with the ExecuteUpdateAsync calls below, so clear to make sure no existing tracked entities cause issues
        var query = _context.Iso3166Countries.IgnoreSoftDeleteFilter(); // soft deleted rows are included so they can be restored or kept deleted as needed
        var tableName = nameof(_context.Iso3166Countries);
        var any = await query.AnyAsync(cancellationToken);
        if (any && request.Method != SeedApplicationDatabaseMethod.Full)
        {
            _logger.LogDebug(LogEventId, "Skipping {TableName} as it already has records", tableName);
            return result;
        }

        _logger.LogDebug(LogEventId, "Updating all records with IsBeingSeeded = true");
        await query.ExecuteUpdateAsync(c => c.SetProperty(p => p.IsBeingSeeded, p => true), cancellationToken);

        var requestStream = new Iso3166CountriesResourceStreamRequest
        {
            Assembly = typeof(IAssemblyReference).Assembly,
            ResourceName = CsvResourceName,
        };

        // the reference data is streamed and processed in batches so memory use and the number of database round trips stay bounded
        var batch = new List<Iso3166Country>(request.BatchSize.Value);
        _logger.LogDebug(LogEventId, "Starting comparison of data to determine if any records need to be inserted or updated");
        _logger.LogDebug(LogEventId, "Creating stream for csv resource = {ResourceName}", requestStream.ResourceName);
        await foreach (var item in _mediator.CreateStream(requestStream, cancellationToken))
        {
            ++result.ReferenceCount;
            batch.Add(item);
            if (batch.Count == request.BatchSize)
            {
                await SeedBatch(batch: batch, query: query, request: request, result: result, cancellationToken: cancellationToken);
            }
        }
        if (batch.Count > 0) // for potential partial batch at end
        {
            await SeedBatch(batch: batch, query: query, request: request, result: result, cancellationToken: cancellationToken);
        }

        // soft deletes (any records with IsBeingSeeded == true since this was set to false for all inserts/updates above)
        _logger.LogDebug(LogEventId, "Determining if any records need to be (soft) deleted");
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        result.Deletes = await query
            .Where(c => c.IsBeingSeeded)
            .ExecuteUpdateAsync(c => c
                .SetProperty(p => p.DeletedById, p => request.By.Id)
                .SetProperty(p => p.DeletedByTypeId, p => request.By.SystemEntityType.Id)
                .SetProperty(p => p.DeletedOn, p => now)
                .SetProperty(p => p.ModifiedById, p => request.By.Id)
                .SetProperty(p => p.ModifiedByTypeId, p => request.By.SystemEntityType.Id)
                .SetProperty(p => p.ModifiedOn, p => now), cancellationToken);

        _logger.LogInformation(LogEventId, "Seeded {TableName}: reference count = {CountReference}, inserts = {CountInserts}, updates = {CountUpdates}, deletes = {CountDeletes}", tableName, result.ReferenceCount, result.Inserts, result.Updates, result.Deletes);
        return result;
    }

    private async Task SeedBatch(List<Iso3166Country> batch, IQueryable<Iso3166Country> query, SeedIso3166CountriesRequest request, SeedIso3166CountriesResult result, CancellationToken cancellationToken)
    {
        ++_batchNumber;
        var isoIds = batch.Select(x => x.IsoId).ToList();
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var existingByIsoId = await query.AsTracking().Where(x => isoIds.Contains(x.IsoId)).ToDictionaryAsync(x => x.IsoId, cancellationToken); // single query per batch
        foreach (var item in batch)
        {
            if (!existingByIsoId.TryGetValue(item.IsoId, out var countryExisting))
            {
                item.Id = _context.CreateSequentialGuid();
                item.IsBeingSeeded = false;
                item.SetCreatedAndModifiedBy(request.By, on: now);
                _context.Iso3166Countries.Add(item);
                ++result.Inserts;
            }
            else
            {
                countryExisting.IsBeingSeeded = false;
                if (!countryExisting.IsEquivalentTo(item) || countryExisting.IsDeleted) // referenced items that were previously soft deleted are restored
                {
                    countryExisting.UpdateFrom(item);
                    countryExisting.SetNotDeletedAndModifiedBy(request.By, on: now);
                    ++result.Updates;
                }
            }
        }
        _logger.LogDebug(LogEventId, "Saving changes for batch {BatchNumber}", _batchNumber);
        await _context.SaveChangesAsync(cancellationToken);
        _context.ChangeTracker.Clear(); // no reason to track any inserted/updated items once they are saved
        batch.Clear();
    }
}
