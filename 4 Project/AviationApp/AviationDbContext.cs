using Microsoft.EntityFrameworkCore;

namespace AviationApp;

public class AviationDbContext : DbContext
{
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Airport> Airports => Set<Airport>();
    public DbSet<Aircraft> Aircrafts => Set<Aircraft>();
    public DbSet<AircraftSpecs> AircraftSpecs => Set<AircraftSpecs>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=AviationDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AircraftSpecs>()
            .HasOne(s => s.Aircraft)
            .WithOne(a => a.Specs)
            .HasForeignKey<AircraftSpecs>(s => s.AircraftId);
    }
}