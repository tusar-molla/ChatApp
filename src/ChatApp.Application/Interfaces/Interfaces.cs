using ChatApp.Application.DTOs;
using ChatApp.Domain.Entities;

namespace ChatApp.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> FindByUserNameAsync(string userName, CancellationToken ct = default);
    /// <summary>Returns false when the user name is already taken.</summary>
    Task<bool> TryAddAsync(User user, CancellationToken ct = default);
    Task<IReadOnlyList<UserDto>> ListAsync(int page, int pageSize, CancellationToken ct = default);
}

public interface IChatRepository
{
    Task<IReadOnlyList<RoomDto>> ListRoomsAsync(CancellationToken ct = default);
    Task<bool> RoomExistsAsync(int roomId, CancellationToken ct = default);
    /// <summary>Newest messages older than beforeId, returned oldest first.</summary>
    Task<IReadOnlyList<MessageDto>> GetMessagesAsync(int roomId, long? beforeId, int take, CancellationToken ct = default);
    Task AddMessageAsync(Message message, CancellationToken ct = default);
}

public interface IPasswordService
{
    string Hash(User user, string password);
    bool Verify(User user, string password);
}

public interface ITokenService
{
    string CreateToken(User user);
}
