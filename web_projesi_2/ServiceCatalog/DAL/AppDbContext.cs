using Microsoft.EntityFrameworkCore;
using ServiceCatalog.Models.Entities;

namespace ServiceCatalog.DAL;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<SysAdmin> SysAdmins { get; set; }
    public DbSet<KonteynerServis> KonteynerServisler { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SysAdmin>()
            .HasIndex(s => s.Username)
            .IsUnique();

        modelBuilder.Entity<KonteynerServis>()
            .Property(k => k.MimariSemasi)
            .HasColumnType("VARBINARY(MAX)");
    }
}
