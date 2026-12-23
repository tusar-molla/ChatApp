using ChatApp.Application.DTOs;
using ChatApp.Application.Interfaces;
using ChatApp.Application.Services;
using ChatApp.Domain.Entities;

namespace ChatApp.Tests;

public class ServiceTests
{
    [Fact]
    public async Task Register_NormalizesUserName_AndRejectsDuplicate()
    {
        var auth = new AuthService(new FakeUsers(), new FakePasswords(), new FakeTokens());
        // Throwaway test value, used only in memory.
        var request = new RegisterRequest("  Demo ", "unit-test-only");

        var first = await auth.RegisterAsync(request);
        var second = await auth.RegisterAsync(request);

        Assert.Equal("demo", first!.UserName);
        Assert.Equal(Roles.User, first.Role);
        Assert.Null(second);
    }

    [Fact]
    public async Task Send_RejectsBlankMessage_AndStoresTrimmedText()
    {
        var repository = new FakeChat();
        var chat = new ChatService(repository);

        await Assert.ThrowsAsync<ArgumentException>(() => chat.SendAsync(1, Guid.NewGuid(), "demo", "   "));
        var sent = await chat.SendAsync(1, Guid.NewGuid(), "demo", " hello ");

        Assert.Equal("hello", sent.Text);
        Assert.Single(repository.Saved);
    }

    private class FakeUsers : IUserRepository
    {
        private readonly Dictionary<string, User> _users = [];

        public Task<User?> FindByUserNameAsync(string userName, CancellationToken ct = default) =>
            Task.FromResult(_users.GetValueOrDefault(userName));

        public Task<bool> TryAddAsync(User user, CancellationToken ct = default) =>
            Task.FromResult(_users.TryAdd(user.UserName, user));

        public Task<IReadOnlyList<UserDto>> ListAsync(int page, int pageSize, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<UserDto>>([]);
    }

    private class FakeChat : IChatRepository
    {
        public List<Message> Saved { get; } = [];

        public Task<IReadOnlyList<RoomDto>> ListRoomsAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<RoomDto>>([]);

        public Task<bool> RoomExistsAsync(int roomId, CancellationToken ct = default) => Task.FromResult(roomId == 1);

        public Task<IReadOnlyList<MessageDto>> GetMessagesAsync(int roomId, long? beforeId, int take, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<MessageDto>>([]);

        public Task AddMessageAsync(Message message, CancellationToken ct = default)
        {
            Saved.Add(message);
            return Task.CompletedTask;
        }
    }

    private class FakePasswords : IPasswordService
    {
        public string Hash(User user, string password) => "hashed";
        public bool Verify(User user, string password) => true;
    }

    private class FakeTokens : ITokenService
    {
        public string CreateToken(User user) => "token";
    }
}
