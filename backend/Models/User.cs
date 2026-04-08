namespace backend.Models;

// This class represents a User in our database.
// Entity Framework will create a "Users" table based on this class.
// Each property becomes a column in the table.
public class User
{
    public int Id { get; set; }                    // Primary key - auto-incremented by the database
    public required string Name { get; set; }       // User's display name (e.g. "John Doe")
    public required string Email { get; set; }      // User's email - used for login (must be unique)
    public required string PasswordHash { get; set; } // Hashed password - we NEVER store plain text passwords
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // When the account was created
}
