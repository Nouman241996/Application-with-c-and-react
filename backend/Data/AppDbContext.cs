using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

// AppDbContext is the bridge between our C# code and the SQLite database.
// It inherits from DbContext (provided by Entity Framework Core).
// Think of it as: "Hey EF Core, here's what my database looks like."
public class AppDbContext : DbContext
{
    // Constructor - receives database connection settings from Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSet<User> = a "Users" table in the database.
    // We can query it like: db.Users.Where(u => u.Email == "test@test.com")
    public DbSet<User> Users => Set<User>();

    // OnModelCreating lets us configure extra database rules
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Add a UNIQUE constraint on Email column
        // This means no two users can have the same email
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
