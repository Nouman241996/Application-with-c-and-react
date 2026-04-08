using System.Text;
using backend.Data;
using backend.Endpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

// ==================== 1. CREATE THE APP BUILDER ====================
// This is where we configure all the services (dependencies) our app needs
var builder = WebApplication.CreateBuilder(args);

// Adds support for OpenAPI (Swagger) documentation
builder.Services.AddOpenApi();

// ==================== 2. DATABASE SETUP ====================
// Register Entity Framework with SQLite database
// "DefaultConnection" comes from appsettings.json → ConnectionStrings section
// This means: "use a file called app.db as the database"
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ==================== 3. JWT AUTHENTICATION SETUP ====================
// Tell the app: "when a request comes in with a JWT token, validate it like this"
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,             // Check who created the token
            ValidateAudience = true,           // Check who the token is for
            ValidateLifetime = true,           // Check if the token has expired
            ValidateIssuerSigningKey = true,   // Verify the token's signature
            ValidIssuer = builder.Configuration["Jwt:Issuer"],     // Must match "MyApp"
            ValidAudience = builder.Configuration["Jwt:Audience"], // Must match "MyApp"
            IssuerSigningKey = new SymmetricSecurityKey(            // The secret key used to sign tokens
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// Enable authorization (lets us use [Authorize] on protected endpoints later)
builder.Services.AddAuthorization();

// ==================== 4. CORS (Cross-Origin Resource Sharing) ====================
// The frontend (localhost:3000) and backend (localhost:5204) are on different ports.
// Browsers block cross-origin requests by default for security.
// This tells the backend: "allow requests from localhost:3000"
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000") // Frontend URL
              .AllowAnyHeader()                      // Allow any HTTP headers
              .AllowAnyMethod();                      // Allow GET, POST, PUT, DELETE, etc.
    });
});

// ==================== 5. BUILD THE APP ====================
var app = builder.Build();

// ==================== 6. AUTO-CREATE DATABASE ====================
// On startup, check if the database exists. If not, create it
// with all the tables defined in AppDbContext.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Creates app.db file + Users table if they don't exist
}

// ==================== 7. MIDDLEWARE PIPELINE ====================
// Middleware runs in ORDER for every request. Order matters!
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Swagger docs only in development
}

app.UseCors();            // Step 1: Check CORS (is this origin allowed?)
app.UseAuthentication();  // Step 2: Read JWT token from request header
app.UseAuthorization();   // Step 3: Check if the user has permission

// ==================== 8. MAP ROUTES ====================
// Register our auth endpoints: POST /api/auth/register and POST /api/auth/login
app.MapAuthEndpoints();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
