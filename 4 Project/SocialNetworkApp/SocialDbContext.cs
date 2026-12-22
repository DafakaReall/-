using Microsoft.EntityFrameworkCore;

namespace SocialNetworkApp;

public class SocialDbContext : DbContext
{
    public DbSet<UserProfile> Users => Set<UserProfile>();
    public DbSet<Friendship> Friendships => Set<Friendship>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<WallPost> WallPosts => Set<WallPost>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=SocialNetworkDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Friendship>()
            .HasIndex(f => new { f.UserId, f.FriendId })
            .IsUnique();

        modelBuilder.Entity<WallPost>()
            .HasOne(w => w.ProfileOwner)
            .WithMany(u => u.WallPosts)
            .HasForeignKey(w => w.ProfileOwnerId);
    }
}