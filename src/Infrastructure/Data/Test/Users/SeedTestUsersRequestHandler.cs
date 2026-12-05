using Desic.Application.Common;
using Desic.Application.Common.Infrastructure;
using Desic.Domain.Users;
using Desic.Domain.Users.Test;
using DispatchR.Abstractions.Send;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Desic.Infrastructure.Data.Test.Users;

public sealed class SeedTestUsersRequestHandler(ApplicationDbContext context, ILogger<SeedTestUsersRequestHandler> logger) : IRequestHandler<SeedTestUsersRequest, Task<SeedTestUsersResult>>
{
    private readonly ApplicationDbContext _context = context;
    private readonly ILogger<SeedTestUsersRequestHandler> _logger = logger;

    private const int DefaultCount = 10;
    private const int LogEventId = LogEvents.SeedTestUsers;

    public async Task<SeedTestUsersResult> Handle(SeedTestUsersRequest request, CancellationToken cancellationToken)
    {
        var result = new SeedTestUsersResult();
        var dbSet = _context.Users;
        var query = dbSet.IgnoreSoftDeleteFilter(); // soft deleted rows are included since they still exist (and occupy keys)
        var tableName = nameof(_context.Users);

        var any = await query.AnyAsync(cancellationToken);
        if (any && request.Method != SeedApplicationDatabaseMethod.Full)
        {
            _logger.LogDebug(LogEventId, "Skipping {TableName} as it already has records", tableName);
            return result;
        }

        var items = await TestUsers.Generate(request.Count ?? DefaultCount, by: request.By, cancellationToken: cancellationToken).ToListAsync(cancellationToken: cancellationToken);
        result.ReferenceCount = items.Count;
        if (!any) // fast method
        {
            await dbSet.AddRangeAsync(items, cancellationToken);
            result.Inserts = await _context.SaveChangesAsync(cancellationToken);
        }
        else // full method
        {
            var itemsToAdd = new List<User>();
            var ids = items.Select(x => x.Id).ToList();
            var usernames = items.Select(x => x.Username).ToList();
            var existing = await query.Where(x => ids.Contains(x.Id) || usernames.Contains(x.Username)).Select(x => new { x.Id, x.Username }).ToListAsync(cancellationToken); // single query
            var existingIds = existing.Select(x => x.Id).ToHashSet();
            var existingUsernames = existing.Select(x => x.Username).ToHashSet(StringComparer.OrdinalIgnoreCase); // matches the database comparison (e.g. sql server's default case insensitive collation)
            foreach (var item in items)
            {
                if (!existingIds.Contains(item.Id) && !existingUsernames.Contains(item.Username)) // inserts
                {
                    itemsToAdd.Add(item);
                    ++result.Inserts;
                }
                // no updates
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
