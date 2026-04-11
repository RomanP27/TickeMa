using Microsoft.EntityFrameworkCore;
using TickeMa.Core.Database;
using TickeMa.Core.ValueObjects;
using TickeMa.Halls.Contracts;

namespace TickeMa.Halls.Management
{
    public class DeleteHallHandler(ServerDbContext db, ILogger<IDeleteHallHandler> logger) : IDeleteHallHandler
    {
        public async Task<Result<bool>> HandleAsync(Guid hallId, CancellationToken token = default)
        {
            await using var transaction = await db.Database.BeginTransactionAsync(token);
            try
            {
                var hallAffected = await db.Halls
                    .Where(h => h.Id == hallId)
                    .ExecuteUpdateAsync(s => s.SetProperty(h => h.IsDeleted, h => true), token);

                if (hallAffected == 0)
                {
                    await transaction.RollbackAsync(token);
                    logger.LogWarning("The hall with {Guid} not found or already deleted.", hallId);
                    return Result<bool>.CreateFailed($"The hall with guid {hallId} not found.", ResultType.NotFound);
                }

                await db.HallObjects
                    .Where(ho => ho.HallId == hallId)
                    .ExecuteUpdateAsync(s => s.SetProperty(ho => ho.IsDeleted, ho => true), token);

                await transaction.CommitAsync(token);
                db.ChangeTracker.Clear();
                return Result<bool>.CreateSuccess(true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(token);
                logger.LogError(ex, "Error deleting hall {Guid}", hallId);
                throw;
            }
        }
    }
}
