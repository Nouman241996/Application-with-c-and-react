namespace backend.Models;

// DTOs (Data Transfer Objects) - these define the shape of data
// sent between the frontend and backend.
// "record" is a C# shorthand for a simple class with read-only properties.

// What the frontend sends when a user signs up
public record RegisterRequest(string Name, string Email, string Password);

// What the frontend sends when a user logs in
public record LoginRequest(string Email, string Password);

// What the backend sends back after successful login/signup
// Contains a JWT token (for future authenticated requests) + user info
public record AuthResponse(string Token, string Name, string Email);
