using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using TickeMa.Core.Booking;
using TickeMa.Core.Domain;
using TickeMa.Core.Enums;
using TickeMa.Core.Schema;

namespace TickeMa.Core.Database
{
    public class ServerDbContext : DbContext
    {
        public ServerDbContext(DbContextOptions<ServerDbContext> opt) : base(opt) { }
        public DbSet<Hall> Halls { get; private set; }
        public DbSet<SchemaElement> HallSchema { get; private set; }
        public DbSet<BookableElement> BookableElemets { get; private set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //Setting entities
            //Hall
            modelBuilder.Entity<Hall>(entity =>
            {
                entity.ToTable("halls", schema: "cinema");
                entity.HasQueryFilter(e => !e.IsDeleted);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                // Map Postgres xmin system column as optimistic concurrency token
                entity.Property(e => e.Xmin).HasColumnName("xmin").IsConcurrencyToken().ValueGeneratedOnAddOrUpdate();
                entity.HasIndex(e => e.Name).IsUnique().HasFilter("\"is_deleted\" = false");
                entity.Property(e => e.Status).HasConversion<string>();

            });
            //HallElements
            modelBuilder.Entity<SchemaElement>(entity =>
            {
                entity.ToTable("hall_schema", schema: "cinema");
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.HasQueryFilter(e => !e.IsDeleted);
                // Map Postgres xmin system column as optimistic concurrency token for elements as well
                entity.Property(e => e.Xmin).HasColumnName("xmin").IsConcurrencyToken().ValueGeneratedOnAddOrUpdate();
                // Связь: у объекта один зал, у зала много объектов
                entity.HasOne(ho => ho.Hall)
                      .WithMany(h => h.Schema)
                      .HasForeignKey(ho => ho.HallId).OnDelete(DeleteBehavior.Restrict);
                entity.ComplexProperty(e => e.Coordinates, x => 
                {
                    x.Property(cord => cord.X);
                    x.Property(cord => cord.Y);
                });
                entity.HasIndex(e => new { e.HallId, e.Coordinates.X, e.Coordinates.Y }).IsUnique().HasFilter("\"is_deleted\" = false");
                entity.HasDiscriminator(e => e.Type)
                .HasValue<Seat>(HallElementType.Seat)
                .HasValue<SofaSlice>(HallElementType.SofaSlice);
            });
            //Seats
            modelBuilder.Entity<Seat>(entity =>
            {
                entity.Property(e => e.State).HasConversion<string>();
                entity.Property(e => e.Category).HasConversion<string>();
            });
            modelBuilder.Entity<SofaSlice>(entity =>
            {
                entity.HasOne(s => s.Sofa)
                      .WithMany(s => s.Slices)
                      .HasForeignKey(s => s.SofaId).OnDelete(DeleteBehavior.Restrict);
            });
            //BookableElements
            modelBuilder.Entity<BookableElement>(entity => 
            {
                entity.Property(e => e.Id).ValueGeneratedNever();

            
            })
        }
    }
}
