using TickeMa.Core.Database;
using TickeMa.Core.Domain;
using TickeMa.Core.Enums;
using TickeMa.Core.ValueObjects;

namespace TickeMa.Halls.Management
{
    public class SettingSchemaHandler(ServerDbContext db)
    {
        public async Task<Result<bool>> HandleAsync(Guid id, bool ignoreQueryFilters = false, CancellationToken token = default)
        {
            using var transaction = await db.Database.BeginTransactionAsync();
            return Result<bool>.CreateSuccess(true);
        }
    }
    public class SettingSchemaCommand
    {
        public Dictionary<Coordinates, ElementAction> _commands;
        public SettingSchemaCommand(IReadOnlyCollection<ElementAction> commands)
        {
            //_commands = commands;
        }

    }
    public record ElementAction(Coordinates Cord, ElementActionType ActType, ElementDto Element = null!);
    public enum ElementActionType
    {
        None = 0,
        Add,
        Update,
        Delete
    }
    public record ElementDto(Coordinates Cord, Guid Id = default);
    public record SeatDto(Coordinates Cord, Guid Id = default, string Row = "", string Number = "", SeatCategory Category = default) : ElementDto(Cord, Id);
    public record SofaDto(Coordinates[] Cords, Guid Id = default) : ElementDto(Cords[0], Id);
}
