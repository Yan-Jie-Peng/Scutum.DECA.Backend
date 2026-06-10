using Microsoft.EntityFrameworkCore;

namespace Scutum.Data.Models;

public partial class ScutumContext
{
    public virtual DbSet<AdapterSyncOutbox> AdapterSyncOutbox { get; set; }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdapterSyncOutbox>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("AdapterSyncOutbox");
            entity.Property(e => e.SourceType).HasMaxLength(50).IsRequired();
            entity.Property(e => e.AdapterTable).HasMaxLength(50).IsRequired();
            entity.Property(e => e.LastError).HasMaxLength(500);
            entity.HasIndex(e => new { e.SourceType, e.SourceId });
            entity.HasIndex(e => e.SyncStatus);
        });
    }
}
