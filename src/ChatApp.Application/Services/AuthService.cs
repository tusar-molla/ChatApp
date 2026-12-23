using ChatApp.Application.DTOs;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;

namespace ChatApp.Application.Services;

public class AuthService(IUserRepository users, IPasswordService passwords, ITokenService tokens)
{
    public const int MinPasswordLength = 8;

    /// <summary>Returns null when the user name is already taken.</summary>
    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var userName = Normalize(request.UserName);
        if (userName.Length is < 3 or > 30)
            throw new ArgumentException("User name must be 3 to 30 characters.");
        if (request.Password is null || request.Password.Length is < MinPasswordLength or > 128)
            throw new ArgumentException($"Password must be {MinPasswordLength} to 128 characters.");

        var user = new User { UserName = userName };
        user.PasswordHash = passwords.Hash(user, request.Password);

        return await users.TryAddAsync(user, ct) ? ToResponse(user) : null;
    }

    /// <summary>Returns null when the user name or password is wrong.</summary>
    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await users.FindByUserNameAsync(Normalize(request.UserName), ct);
        if (user is null || !passwords.Verify(user, request.Password ?? string.Empty))
            return null;

        return ToResponse(user);
    }

    public static string Normalize(string? userName) => (userName ?? string.Empty).Trim().ToLowerInvariant();

    private AuthResponse ToResponse(User user) =>
        new(tokens.CreateToken(user), user.Id, user.UserName, user.Role);
}
