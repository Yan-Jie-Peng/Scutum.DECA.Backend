using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scutum.AdapterDb.Models;

namespace Scutum.AdapterDb;

/// <summary>
/// 中间库（AdapterDb）EF 上下文，映射第三方系统与 MES 的表驱动交换表。
/// </summary>
public class AdapterDbContext : DbContext
{
    public AdapterDbContext(DbContextOptions<AdapterDbContext> options)
        : base(options)
    {
    }

    /// <summary>第三方推送的存货主数据（入站 Ex）</summary>
    public virtual DbSet<ExInventory> ExInventory { get; set; }

    /// <summary>第三方下发的制造订单（入站 Rx）</summary>
    public virtual DbSet<RxMfgOrder> RxMfgOrder { get; set; }

    /// <summary>MES 回传制造订单状态（出站 Tx）</summary>
    public virtual DbSet<TxMfgOrder> TxMfgOrder { get; set; }

    /// <summary>第三方推送的领料/收料信息（入站 Rx）</summary>
    public virtual DbSet<RxMaterialInfo> RxMaterialInfo { get; set; }

    /// <summary>MES 回传退料等信息（出站 Tx）</summary>
    public virtual DbSet<TxMaterialInfo> TxMaterialInfo { get; set; }

    /// <summary>MES 回传成品入库（出站 Tx）</summary>
    public virtual DbSet<TxProductInfo> TxProductInfo { get; set; }

    /// <summary>第三方推送的成品退回（入站 Rx）</summary>
    public virtual DbSet<RxProductInfo> RxProductInfo { get; set; }

    /// <summary>第三方推送的 IQC 检验通知（入站 Rx）</summary>
    public virtual DbSet<RxIqcNotification> RxIqcNotification { get; set; }

    /// <summary>第三方推送的 OQC 检验通知（入站 Rx）</summary>
    public virtual DbSet<RxOqcNotification> RxOqcNotification { get; set; }

    /// <summary>MES 回传 IQC 检验结果（出站 Tx）</summary>
    public virtual DbSet<TxIqcResult> TxIqcResult { get; set; }

    /// <summary>MES 回传 OQC 检验结果（出站 Tx）</summary>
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

        ConfigureTimestampWithoutTimeZone(
            modelBuilder.Entity<ExInventory>(),
            e => e.EffectiveDate);
        ConfigureTimestampWithoutTimeZone(
            modelBuilder.Entity<RxMfgOrder>(),
            e => e.PlanStartTime,
            e => e.PlanEndTime);
        ConfigureTimestampWithoutTimeZone(
            modelBuilder.Entity<TxMfgOrder>(),
            e => e.ActlStartTime,
            e => e.ActlEndTime);
    }

    private const string TimestampWithoutTimeZone = "timestamp without time zone";

    private static void ConfigureAdapterTable<T>(ModelBuilder modelBuilder, string tableName, string rcdStatusIndex)
        where T : AdapterRecordBase
    {
        var entity = modelBuilder.Entity<T>();
        entity.ToTable(tableName);
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).UseIdentityColumn();
        entity.Property(e => e.RcdInfo).HasMaxLength(500).IsRequired();
        entity.Property(e => e.RcdTimestamp).HasColumnType(TimestampWithoutTimeZone);
        entity.HasIndex(e => e.RcdStatus).HasDatabaseName(rcdStatusIndex);
    }

    private static void ConfigureTimestampWithoutTimeZone<TEntity>(
        EntityTypeBuilder<TEntity> entity,
        params System.Linq.Expressions.Expression<Func<TEntity, DateTime>>[] properties)
        where TEntity : class
    {
        foreach (var property in properties)
            entity.Property(property).HasColumnType(TimestampWithoutTimeZone);
    }
}
