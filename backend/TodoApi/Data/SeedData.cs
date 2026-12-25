using TodoApi.Models;

namespace TodoApi.Data;

/// <summary>Demo data inserted by the InitialCreate migration.</summary>
public static class SeedData
{
    public const string DemoEmail = "demo@example.com";
    public const string DemoPassword = "Demo@1234"; // for reference only; only the hash is stored
    public const string DemoPasswordHash = "$2b$11$PAduYLXi0cP/fUOKVXnRyOCdi4m.14Pc/hcEQv//SlfV64YlHWd7e";

    public static readonly Guid DemoUserId = new("11111111-1111-1111-1111-111111111111");
    private static readonly DateTime Stamp = new(2025, 1, 1, 9, 0, 0, DateTimeKind.Utc);

    public static User DemoUser() => new()
    {
        Id = DemoUserId,
        Email = DemoEmail,
        DisplayName = "Demo User",
        PasswordHash = DemoPasswordHash,
        CreatedAt = Stamp
    };

    public static TodoItem[] DemoTodos() =>
    [
        Todo(1, "Tick this task to mark it as done", false),
        Todo(2, "Add a task of your own", false),
        Todo(3, "Try the Pending and Done filters", false),
        Todo(4, "Remove a task you no longer need", false),
        Todo(5, "Sign in to the app", true),
    ];

    private static TodoItem Todo(int n, string title, bool done) => new()
    {
        Id = new Guid($"aaaaaaaa-0000-0000-0000-{n:D12}"),
        Title = title,
        IsDone = done,
        CreatedAt = Stamp.AddMinutes(n),
        UserId = DemoUserId
    };
}
