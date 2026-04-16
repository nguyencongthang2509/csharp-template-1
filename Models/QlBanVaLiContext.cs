using Microsoft.EntityFrameworkCore;

namespace ExamWeb.Models;

public partial class QlBanVaLiContext : DbContext
{
    public QlBanVaLiContext()
    {
    }

    public QlBanVaLiContext(DbContextOptions<QlBanVaLiContext> options)
        : base(options)
    {
    }

    // TODO: Thêm các DbSet entity sau khi có database mới
    // public virtual DbSet<YourEntity> YourEntities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // TODO: Thêm cấu hình entity sau khi có database mới
        
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
