using Microsoft.EntityFrameworkCore;
using Scutum.AdapterDb.Models;

namespace Scutum.AdapterDb;

public class AdapterDbContext : DbContext
{
    public AdapterDbContext(DbContextOptions<AdapterDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ExInventory> ExInventory { get; set; }
    public virtual DbSet<RxMfgOrder> RxMfgOrder { get; set; }
    public virtual DbSet<TxMfgOrder> TxMfgOrder { get; set; }
    public virtual DbSet<RxMaterialInfo> RxMaterialInfo { get; set; }
    public virtual DbSet<TxMaterialInfo> TxMaterialInfo { get; set; }
    public virtual DbSet<TxProductInfo> TxProductInfo { get; set; }
    public virtual DbSet<RxProductInfo> RxProductInfo { get; set; }
    public virtual DbSet<RxIqcNotification> RxIqcNotification { get; set; }
    public virtual DbSet<RxOqcNotification> RxOqcNotification { get; set; }
    public virtual DbSet<TxIqcResult> TxIqcResult { get; set; }
    public virtual DbSet<TxOqcResult> TxOqcResult { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureAdapterTable<ExInventory>(modelBuilder, "ExInventory", "IX_INVEX_RCDSTS");
        ConfigureAdapterTable<RxMfgOrder>(modelBuilder, "RxMfgOrder", "IX_RMO_RCDSTS");
        ConfigureAdapterTable<TxMfgOrder>(modelBuilder, "TxMfgOrder", "IX_TMO_RCDSTS");
        ConfigureAdapterTable<RxMaterialInfo>(modelBuilder, "RxMaterialInfo", "IX_RMI_RCDSTS");
        ConfigureAdapterTable<TxMaterialInfo>(modelBuilder, "TxMaterialInfo", "IX_TMI_RCDSTS");
        ConfigureAdapterTable<TxProductInfo>(modelBuilder, "TxProductInfo", "IX_TPI_RCDSTS");
        ConfigureAdapterTable<RxProductInfo>(modelBuilder, "RxProductInfo", "IX_RPI_RCDSTS");
        ConfigureAdapterTable<RxIqcNotification>(modelBuilder, "RxIqcNotification", "IX_INTFY_RCDSTS");
        ConfigureAdapterTable<RxOqcNotification>(modelBuilder, "RxOqcNotification", "IX_ONTFY_RCDSTS");
        ConfigureAdapterTable<TxIqcResult>(modelBuilder, "TxIqcResult", "IX_INTFY_RCDSTS2");
        ConfigureAdapterTable<TxOqcResult>(modelBuilder, "TxOqcResult", "IX_ONTFY_RCDSTS2");
    }

    private static void ConfigureAdapterTable<T>(ModelBuilder modelBuilder, string tableName, string rcdStatusIndex)
        where T : AdapterRecordBase
    {
        var entity = modelBuilder.Entity<T>();
        entity.ToTable(tableName);
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).UseIdentityColumn();
        entity.Property(e => e.RcdInfo).HasMaxLength(500).IsRequired();
        entity.HasIndex(e => e.RcdStatus).HasDatabaseName(rcdStatusIndex);
    }
}
