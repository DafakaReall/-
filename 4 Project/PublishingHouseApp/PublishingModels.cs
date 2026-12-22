using Microsoft.EntityFrameworkCore;

namespace PublishingHouseApp;

public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public List<Book> Books { get; set; } = new();
}

public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Book> Books { get; set; } = new();
}

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public int PublisherId { get; set; }
    public Author Author { get; set; } = null!;
    public Publisher Publisher { get; set; } = null!;
}

public class PublishingHouseContext : DbContext
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Publisher> Publishers => Set<Publisher>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=PublishingHouse;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    public List<Author> GetAllAuthors() => Authors.AsNoTracking().OrderBy(a => a.FullName).ToList();
    public List<Publisher> GetAllPublishers() => Publishers.AsNoTracking().OrderBy(p => p.Name).ToList();
    public List<Book> GetAllBooks() =>
        Books.AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .OrderBy(b => b.Title)
            .ToList();
}