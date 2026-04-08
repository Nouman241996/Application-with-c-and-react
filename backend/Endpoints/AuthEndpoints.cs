using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace backend.Endpoints;

// This file contains ALL the authentication API endpoints (register + login).
// It uses the "Minimal API" style in .NET — no controllers needed.
public static class AuthEndpoints
{
    // This is an "extension method" — it lets us call app.MapAuthEndpoints() in Program.cs
    public static void MapAuthEndpoints(this WebApplication app)
    {
        // Group all auth routes under /api/auth
        // So: /api/auth/register and /api/auth/login
        var group = app.MapGroup("/api/auth");

        // ==================== REGISTER (Sign Up) ====================
        // POST /api/auth/register
        // Receives: { name, email, password } from the frontend
        // Returns: { token, name, email } on success
        group.MapPost("/register", async (RegisterRequest request, AppDbContext db, IConfiguration config) =>
        {
            // Step 1: Validate — make sure no fields are empty
            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return Results.BadRequest(new { message = "All fields are required." });

            // Step 2: Check password length
            if (request.Password.Length < 6)
                return Results.BadRequest(new { message = "Password must be at least 6 characters." });

            // Step 3: Check if email is already taken
            var existingUser = await db.Users.AnyAsync(u => u.Email == request.Email);
            if (existingUser)
                return Results.Conflict(new { message = "Email already registered." });

            // Step 4: Create user with HASHED password
            // BCrypt.HashPassword turns "mypassword" into something like "$2a$11$K3x..."
            // This is one-way — you can never get the original password back
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            // Step 5: Save the new user to the database
            db.Users.Add(user);
            await db.SaveChangesAsync();

            // Step 6: Generate a JWT token and send it back
            // The frontend will store this token to prove the user is logged in
            var token = GenerateToken(user, config);
            return Results.Ok(new AuthResponse(token, user.Name, user.Email));
        });

        // ==================== LOGIN ====================
        // POST /api/auth/login
        // Receives: { email, password } from the frontend
        // Returns: { token, name, email } on success, or 401 Unauthorized
        group.MapPost("/login", async (LoginRequest request, AppDbContext db, IConfiguration config) =>
        {
            // Step 1: Validate input
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return Results.BadRequest(new { message = "Email and password are required." });

            // Step 2: Find user by email in the database
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            // Step 3: Verify the password
            // BCrypt.Verify takes the plain password and checks it against the stored hash
            // If user doesn't exist OR password doesn't match → return 401
            if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Results.Unauthorized();

            // Step 4: Password is correct! Generate JWT token and send it back
            var token = GenerateToken(user, config);
            return Results.Ok(new AuthResponse(token, user.Name, user.Email));
        });
    }

    // ==================== JWT TOKEN GENERATOR ====================
    // Creates a signed JWT token that contains user info.
    // Think of it like a sealed ID card — anyone can read it,
    // but only our server can create a valid one (because we have the secret key).
    private static string GenerateToken(User user, IConfiguration config)
    {
        // Get the secret key from appsettings.json and create signing credentials
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Claims = data stored inside the token
        // The frontend (or any API) can read these from the token
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // User's ID
            new Claim(ClaimTypes.Name, user.Name),                     // User's name
            new Claim(ClaimTypes.Email, user.Email)                     // User's email
        };

        // Build the token with issuer, audience, claims, expiry, and signature
        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],       // Who created the token (our app)
            audience: config["Jwt:Audience"],   // Who it's intended for (our app)
            claims: claims,                      // User data inside the token
            expires: DateTime.UtcNow.AddDays(7), // Token expires in 7 days
            signingCredentials: credentials       // Signed with our secret key
        );

        // Convert the token object to a string like "eyJhbGci..."
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
