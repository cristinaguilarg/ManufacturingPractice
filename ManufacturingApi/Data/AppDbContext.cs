using ManufacturingApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<RawMaterial> RawMaterials => Set<RawMaterial>();
        public DbSet<WIP> WIPs => Set<WIP>();
        public DbSet<WipRawMaterial> WipRawMaterials => Set<WipRawMaterial>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customer");
                entity.HasIndex(c => c.CustomerCode).IsUnique();
                entity.HasQueryFilter(e => e.Enabled);
            });

            modelBuilder.Entity<RawMaterial>(entity =>
            {
                entity.ToTable("RawMaterial");
                entity.HasIndex(r => r.PartNumber).IsUnique();
                entity.Property(r => r.OnHandQty).HasPrecision(10, 2);
                entity.HasQueryFilter(e => e.Enabled);
            });

            modelBuilder.Entity<WIP>(entity =>
            {
                entity.ToTable("WIP");
                entity.HasIndex(w => w.SerialNumber).IsUnique();
                entity.HasOne(w => w.Customer)
                      .WithMany()
                      .HasForeignKey(w => w.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasQueryFilter(e => e.Enabled);
            });

            modelBuilder.Entity<WipRawMaterial>(entity =>
            {
                entity.ToTable("WipRawMaterial");
                entity.Property(wr => wr.QuantityUsed).HasPrecision(10, 2);
                entity.HasOne(wr => wr.Wip)
                      .WithMany(w => w.WipRawMaterials)
                      .HasForeignKey(wr => wr.WipId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(wr => wr.RawMaterial)
                      .WithMany()
                      .HasForeignKey(wr => wr.RawMaterialId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasQueryFilter(e => e.Enabled);
            });
        }
    }
}
