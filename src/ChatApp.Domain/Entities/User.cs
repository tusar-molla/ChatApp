namespace ChatApp.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string UserName { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.User;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public static class Roles
{
    public const string User = "User";
    public const string Admin = "Admin";
}
