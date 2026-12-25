using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TodoApi.Data;
using TodoApi.Dtos;
using TodoApi.Models;
using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
                  ?? ["http://localhost:5173"];

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(corsOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));

var jwt = builder.Configuration.GetSection("Jwt");
var signingKey = jwt["Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false; // keep "sub" as "sub"
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Applies pending EF Core migrations. The first run creates the tables and inserts the demo data.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// ---------- Auth ----------
var auth = app.MapGroup("/api/auth");

// POST /api/auth/login
auth.MapPost("/login", async (LoginRequest req, AppDbContext db, TokenService tokens) =>
{
    var email = req.Email?.Trim().ToLowerInvariant();
    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(req.Password))
        return Results.BadRequest(new { error = "Email and password are required." });

    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
    if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        return Results.Json(new { error = "Incorrect email or password." }, statusCode: 401);

    return Results.Ok(new AuthResponse(tokens.Create(user), user.Email, user.DisplayName));
});

// POST /api/auth/register
auth.MapPost("/register", async (RegisterRequest req, AppDbContext db, TokenService tokens) =>
{
    var email = req.Email?.Trim().ToLowerInvariant();
    var name = req.DisplayName?.Trim();

    if (string.IsNullOrEmpty(email) || !email.Contains('@') || email.Length > 256)
        return Results.BadRequest(new { error = "Enter a valid email address." });
    if (req.Password is null || req.Password.Length < 8)
        return Results.BadRequest(new { error = "Password must be at least 8 characters." });
    if (await db.Users.AnyAsync(u => u.Email == email))
        return Results.Conflict(new { error = "An account with this email already exists." });

    var user = new User
    {
        Email = email,
        DisplayName = string.IsNullOrEmpty(name) ? email.Split('@')[0] : name[..Math.Min(name.Length, 100)],
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
    };
    db.Users.Add(user);
    await db.SaveChangesAsync();

    return Results.Ok(new AuthResponse(tokens.Create(user), user.Email, user.DisplayName));
});

// ---------- Todos (login required, scoped to the signed-in user) ----------
var todos = app.MapGroup("/api/todos").RequireAuthorization();

// GET /api/todos?status=all|pending|done
todos.MapGet("/", async (string? status, System.Security.Claims.ClaimsPrincipal principal, AppDbContext db) =>
{
    var userId = principal.GetUserId();
    IQueryable<TodoItem> query = db.Todos.Where(t => t.UserId == userId);
    query = status?.ToLowerInvariant() switch
    {
        "done" => query.Where(t => t.IsDone),
        "pending" => query.Where(t => !t.IsDone),
        _ => query
    };
    var items = await query
        .OrderBy(t => t.IsDone)
        .ThenByDescending(t => t.CreatedAt)
        .Select(t => new TodoDto(t.Id, t.Title, t.IsDone, t.CreatedAt))
        .ToListAsync();
    return Results.Ok(items);
});

// POST /api/todos
todos.MapPost("/", async (CreateTodoRequest req, System.Security.Claims.ClaimsPrincipal principal, AppDbContext db) =>
{
    var title = req.Title?.Trim();
    if (string.IsNullOrEmpty(title))
        return Results.BadRequest(new { error = "Title is required." });
    if (title.Length > 200)
        return Results.BadRequest(new { error = "Title must be 200 characters or fewer." });

    var item = new TodoItem { Title = title, UserId = principal.GetUserId() };
    db.Todos.Add(item);
    await db.SaveChangesAsync();
    return Results.Created($"/api/todos/{item.Id}", new TodoDto(item.Id, item.Title, item.IsDone, item.CreatedAt));
});

// PATCH /api/todos/{id}/toggle
todos.MapPatch("/{id:guid}/toggle", async (Guid id, System.Security.Claims.ClaimsPrincipal principal, AppDbContext db) =>
{
    var userId = principal.GetUserId();
    var item = await db.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    if (item is null) return Results.NotFound();
    item.IsDone = !item.IsDone;
    await db.SaveChangesAsync();
    return Results.Ok(new TodoDto(item.Id, item.Title, item.IsDone, item.CreatedAt));
});

// DELETE /api/todos/{id}
todos.MapDelete("/{id:guid}", async (Guid id, System.Security.Claims.ClaimsPrincipal principal, AppDbContext db) =>
{
    var userId = principal.GetUserId();
    var item = await db.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    if (item is null) return Results.NotFound();
    db.Todos.Remove(item);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapHealthChecks("/health");

app.Run();
