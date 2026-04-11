using Microsoft.EntityFrameworkCore;
using TickeMa.Core.Database;
using TickeMa.Core.Domain;
using TickeMa.Core.ValueObjects;
using TickeMa.Halls.Contracts;

namespace TickeMa.Halls.Management
{
    public class CreateHallHandler(ServerDbContext db, ILogger<ICreateHallHandler> logger) : ICreateHallHandler
    {
        public async Task<Result<Hall>> HandleAsync(string name, CancellationToken token = default)
        {
            if (await db.Halls.AnyAsync(x => x.Name == name, token))
            {
                logger.LogInformation("The hall named {name} is exists.", name);
                return Result<Hall>.CreateFailed($"The hall named {name} is exists.", ResultType.Conflict);
            }
            var hall = new Hall(name);
            db.Halls.Add(hall);
            await db.SaveChangesAsync(token);
            return Result<Hall>.CreateSuccess(hall, "Hall created successfully!");
        }
    }
}
