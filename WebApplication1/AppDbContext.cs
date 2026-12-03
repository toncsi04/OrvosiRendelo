using Microsoft.EntityFrameworkCore;
using OrvosApi.Models;

namespace OrvosApi;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Beteg> Betegek => Set<Beteg>();
    public DbSet<Vizsgalat> Vizsgalatok => Set<Vizsgalat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Beteg>()
            .HasKey(b => b.TajSzam);

        modelBuilder.Entity<Vizsgalat>()
            .HasOne(v => v.Beteg)
            .WithMany(b => b.Vizsgalatok)
            .HasForeignKey(v => v.BetegTajSzam)
            .OnDelete(DeleteBehavior.Cascade);
    }
}