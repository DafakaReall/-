using Microsoft.EntityFrameworkCore;
using CompanyProjectsApp;

await using var db = new CompanyDbContext();
await db.Database.EnsureCreatedAsync();

if (!await db.Companies.AnyAsync())
{
    var p1 = new Project { Title = "CRM System" };
    var p2 = new Project { Title = "Mobile App" };

    var company = new Company
    {
        Name = "TechCorp",
        Employees =
        [
            new Employee { FullName = "Іван Коваленко", Projects = [p1, p2] },
            new Employee { FullName = "Олена Шевченко", Projects = [p2] }
        ]
    };

    db.Companies.Add(company);
    await db.SaveChangesAsync();
}

var companyId = await db.Companies
    .Where(c => c.Name == "TechCorp")
    .Select(c => c.Id)
    .FirstAsync();

var projects = await db.Projects
    .AsNoTracking()
    .Where(p => p.Employees.Any(e => e.CompanyId == companyId))
    .Distinct()
    .OrderBy(p => p.Title)
    .ToListAsync();

Console.WriteLine("Проєкти компанії TechCorp:");
foreach (var p in projects)
    Console.WriteLine($"- {p.Title}");