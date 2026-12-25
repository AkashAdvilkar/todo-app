namespace TodoApi.Dtos;

public record LoginRequest(string? Email, string? Password);
public record RegisterRequest(string? DisplayName, string? Email, string? Password);
public record AuthResponse(string Token, string Email, string DisplayName);

public record CreateTodoRequest(string? Title);
public record TodoDto(Guid Id, string Title, bool IsDone, DateTime CreatedAt);
