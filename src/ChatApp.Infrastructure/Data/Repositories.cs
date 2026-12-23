using ChatApp.Application.DTOs;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ChatApp.Infrastructure.Data;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> FindByUserNameAsync(string userName, CancellationToken ct = default) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.UserName == userName, ct);

    public async Task<bool> TryAddAsync(User user, CancellationToken ct = default)
    {
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        // The unique index is the real guard: two requests can register the same name at once.
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            db.Entry(user).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<IReadOnlyList<UserDto>> ListAsync(int page, int pageSize, CancellationToken ct = default) =>
        await db.Users.AsNoTracking()
            .OrderBy(u => u.UserName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserDto(u.Id, u.UserName, u.Role, u.CreatedAtUtc))
            .ToListAsync(ct);
}

public class ChatRepository(AppDbContext db) : IChatRepository
{
    public async Task<IReadOnlyList<RoomDto>> ListRoomsAsync(CancellationToken ct = default) =>
        await db.Rooms.AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(r => new RoomDto(r.Id, r.Name))
            .ToListAsync(ct);

    public Task<bool> RoomExistsAsync(int roomId, CancellationToken ct = default) =>
        db.Rooms.AnyAsync(r => r.Id == roomId, ct);

    public async Task<IReadOnlyList<MessageDto>> GetMessagesAsync(int roomId, long? beforeId, int take, CancellationToken ct = default)
    {
        var messages = await db.Messages.AsNoTracking()
            .Where(m => m.RoomId == roomId && (beforeId == null || m.Id < beforeId))
            .OrderByDescending(m => m.Id)
            .Take(take)
            // Projecting the user name here avoids an N+1 query.
            .Select(m => new MessageDto(m.Id, m.RoomId, m.UserId, m.User!.UserName, m.Text, m.SentAtUtc))
            .ToListAsync(ct);

        messages.Reverse();
        return messages;
    }

    public async Task AddMessageAsync(Message message, CancellationToken ct = default)
    {
        db.Messages.Add(message);
        await db.SaveChangesAsync(ct);
    }
}
