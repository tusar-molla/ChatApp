namespace ChatApp.Application.DTOs;

public record RegisterRequest(string UserName, string Password);
public record LoginRequest(string UserName, string Password);
public record AuthResponse(string Token, Guid UserId, string UserName, string Role);
public record RoomDto(int Id, string Name);
public record MessageDto(long Id, int RoomId, Guid UserId, string UserName, string Text, DateTime SentAtUtc);
public record UserDto(Guid Id, string UserName, string Role, DateTime CreatedAtUtc);
