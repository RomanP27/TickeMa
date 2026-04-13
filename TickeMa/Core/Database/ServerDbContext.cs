using Microsoft.EntityFrameworkCore;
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
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Xmin).HasColumnName("xmin").IsConcurrencyToken().ValueGeneratedOnAddOrUpdate();
                entity.HasIndex(e => e.Name).IsUnique().HasFilter("\"is_deleted\" = false");
                entity.Property(e => e.Status).HasConversion<string>();
                entity.HasMany(e => e.Schema).WithOne(e => e.Hall).HasForeignKey(e => e.HallId).OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(e => e.BookableElements).WithOne(e => e.Hall).HasForeignKey(e => e.HallId).OnDelete(DeleteBehavior.Restrict);
            });
            //HallElements
            modelBuilder.Entity<SchemaElement>(entity =>
            {
                entity.ToTable("hall_schema", schema: "cinema");
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Xmin).HasColumnName("xmin").IsConcurrencyToken().ValueGeneratedOnAddOrUpdate();
                entity.ComplexProperty(e => e.Coordinates, x => 
                {
                    x.Property(cord => cord.X);
                    x.Property(cord => cord.Y);
                });
                entity.HasIndex(e => new { e.HallId, e.Coordinates.X, e.Coordinates.Y }).IsUnique().HasFilter("\"is_deleted\" = false");
                entity.HasDiscriminator(e => e.Type)
                .HasValue<ChildDot>(Schema.ElementType.ChildDot);
            });
            //BookableElements
            modelBuilder.Entity<BookableElement>(entity =>
            {
                entity.ToTable("booking_elements", schema: "cinema");
                entity.HasQueryFilter(e => !e.IsDeleted);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Xmin).HasColumnName("xmin").IsConcurrencyToken().ValueGeneratedOnAddOrUpdate();
                entity.HasDiscriminator(e => e.Type).HasValue<Sofa>(Booking.ElementType.Sofa)
                .HasValue<Seat>(Booking.ElementType.Seat);
            });
            modelBuilder.Entity<Sofa>(entity =>
            {    
                entity.HasMany(e => e.Childs).WithOne().HasForeignKey(e => e.ParentId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Seat>(entity =>
            {
                entity.HasOne(e => e.Child).WithOne().HasForeignKey<ChildDot>(e => e.ParentId).OnDelete(DeleteBehavior.Restrict);
            });

        }
    }
}
