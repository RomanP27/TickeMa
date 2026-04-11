using TickeMa.Core.ValueObjects;
using TickeMa.Core.Database;
using Microsoft.EntityFrameworkCore;
using TickeMa.Halls.Contracts;

namespace TickeMa.Halls.Management
{
    public class RestoreHallHandler(ServerDbContext db, ILogger<IRestoreHallHandler> logger) : IRestoreHallHandler
    {
        public async Task<Result<bool>> HandleAsync(Guid hallId, CancellationToken token = default)
        {
            await using var transaction = await db.Database.BeginTransactionAsync(token);
            try
            {
                if (await db.Halls.AnyAsync(x => x.Id == hallId, token))
                {
                    logger.LogWarning("Hall is not deleted, id: {HallId}", hallId);
                    await transaction.CommitAsync(token);
                    return Result<bool>.CreateFailed("Hall is not deleted", ResultType.Conflict);
                }

                var restored = await db.Halls
                    .IgnoreQueryFilters()
                    .Where(x => x.Id == hallId && x.IsDeleted)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsDeleted, x => false), token);

                if (restored == 0)
                {
                    logger.LogWarning("Hall did not exist in deleted context, id: {HallId}", hallId);
                    await transaction.RollbackAsync(token);
                    return Result<bool>.CreateFailed("Hall did not exist in deleted context", ResultType.NotFound);
                }

                await db.HallObjects
                    .IgnoreQueryFilters()
                    .Where(x => x.HallId == hallId && x.IsDeleted)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsDeleted, x => false), token);

                await transaction.CommitAsync(token);
                db.ChangeTracker.Clear();
                return Result<bool>.CreateSuccess(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while restoring hall, id: {HallId}", hallId);
                await transaction.RollbackAsync(token);
                return Result<bool>.CreateFailed("An error occurred while restoring hall", ResultType.Unexpected);
            }
        }
    }
}
