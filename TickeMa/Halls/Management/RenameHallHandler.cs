using Microsoft.EntityFrameworkCore;
using TickeMa.Core.Database;
using TickeMa.Core.Domain;
using TickeMa.Core.ValueObjects;
using TickeMa.Halls.Contracts;

namespace TickeMa.Halls.Management
{
    public class RenameHallHandler(ServerDbContext db, ILogger<IRenameHallHandler> logger) : IRenameHallHandler
    {
        public async Task<Result<Hall>> HandleAsync(Guid hallId, string newName, CancellationToken token = default)
        {
            var hall = await db.Halls.SingleOrDefaultAsync(x => x.Id == hallId, token);
            if (hall is null)
            {
                logger.LogWarning("The hall with {guid} not found.", hallId);
                return Result<Hall>.CreateFailed($"The hall with guid {hallId} not found.", ResultType.NotFound);
            }
            if (await db.Halls.AnyAsync(x => x.Name == newName && x.Id != hallId, token))
            {
                logger.LogInformation("The name {name} is already taken.", newName);
                return Result<Hall>.CreateFailed($"The name {newName} is already taken.", ResultType.Conflict);
            }
            if (!hall.TryRename(newName)) return Result<Hall>.CreateFailed("The submitted name is same as the hall name.", ResultType.Validation);
            await db.SaveChangesAsync(token);
            return Result<Hall>.CreateSuccess(hall);
        }
    }
}
