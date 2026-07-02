namespace TrueCode.UserService.Application.DTOs;

public record RegisterRequest(string Name, string Password);
public record LoginRequest(string Name, string Password);
public record AuthResponse(string Token);
