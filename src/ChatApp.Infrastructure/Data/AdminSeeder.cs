using ChatApp.Application.Interfaces;
using ChatApp.Application.Services;
using ChatApp.Domain.Entities;

namespace ChatApp.Infrastructure.Data;

public class AdminSeeder(IUserRepository users, IPasswordService passwords)
{
    /// <summary>Creates the first admin. Does nothing if that user name already exists.</summary>
    public async Task SeedAsync(string userName, string password)
    {
        userName = AuthService.Normalize(userName);
        if (await users.FindByUserNameAsync(userName) is not null)
            return;

        var admin = new User { UserName = userName, Role = Roles.Admin };
        admin.PasswordHash = passwords.Hash(admin, password);
        await users.TryAddAsync(admin);
    }
}
