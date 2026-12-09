using Inventory.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Api.Data;

/// <summary>Контекст EF Core для PostgreSQL.</summary>
public class InventoryDbContext : DbContext
{
    /// <summary>Тіньова колонка з автоінкрементом, що задає порядок операцій в історії.</summary>
    public const string SequenceColumn = "Seq";

    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();
    public DbSet<StockOperation> StockOperations => Set<StockOperation>();
    public DbSet<ReplenishmentRequest> ReplenishmentRequests => Set<ReplenishmentRequest>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Product>(b =>
        {
            b.ToTable("products");
            b.HasKey(p => p.Id);
            b.Property(p => p.Sku).HasMaxLength(64).IsRequired();
            b.Property(p => p.Name).HasMaxLength(256).IsRequired();
            b.HasIndex(p => p.Sku).IsUnique();
        });

        model.Entity<Warehouse>(b =>
        {
            b.ToTable("warehouses");
            b.HasKey(w => w.Id);
            b.Property(w => w.Name).HasMaxLength(256).IsRequired();
        });

        model.Entity<StockBalance>(b =>
        {
            b.ToTable("stock_balances");
            b.HasKey(s => new { s.ProductId, s.WarehouseId });
            b.HasOne<Product>().WithMany().HasForeignKey(s => s.ProductId);
            b.HasOne<Warehouse>().WithMany().HasForeignKey(s => s.WarehouseId);
        });

        model.Entity<StockOperation>(b =>
        {
            b.ToTable("stock_operations");
            b.HasKey(o => o.Id);
            b.Property(o => o.Type).HasConversion<string>().HasMaxLength(32);
            b.Property<long>(SequenceColumn).UseIdentityByDefaultColumn();
            b.HasIndex(SequenceColumn);
            b.HasOne<Product>().WithMany().HasForeignKey(o => o.ProductId);
            b.HasOne<Warehouse>().WithMany().HasForeignKey(o => o.WarehouseId);
        });

        model.Entity<ReplenishmentRequest>(b =>
        {
            b.ToTable("replenishment_requests");
            b.HasKey(r => r.Id);
            b.Property(r => r.Status).HasConversion<string>().HasMaxLength(32);
            b.HasOne<Product>().WithMany().HasForeignKey(r => r.ProductId);
            b.HasOne<Warehouse>().WithMany().HasForeignKey(r => r.WarehouseId);
        });
    }
}
