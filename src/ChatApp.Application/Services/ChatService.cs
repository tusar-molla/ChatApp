using ChatApp.Application.DTOs;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;

namespace ChatApp.Application.Services;

public class ChatService(IChatRepository chat)
{
    public Task<IReadOnlyList<RoomDto>> ListRoomsAsync(CancellationToken ct = default) =>
        chat.ListRoomsAsync(ct);

    public Task<bool> RoomExistsAsync(int roomId, CancellationToken ct = default) =>
        chat.RoomExistsAsync(roomId, ct);

    public Task<IReadOnlyList<MessageDto>> GetMessagesAsync(int roomId, long? beforeId, int take, CancellationToken ct = default) =>
        chat.GetMessagesAsync(roomId, beforeId, Math.Clamp(take, 1, 100), ct);

    public async Task<MessageDto> SendAsync(int roomId, Guid userId, string userName, string? text, CancellationToken ct = default)
    {
        text = text?.Trim();
        if (string.IsNullOrEmpty(text) || text.Length > Message.MaxLength)
            throw new ArgumentException($"Message must be 1 to {Message.MaxLength} characters.");
        if (!await chat.RoomExistsAsync(roomId, ct))
            throw new ArgumentException("Room not found.");

        var message = new Message { RoomId = roomId, UserId = userId, Text = text };
        await chat.AddMessageAsync(message, ct);

        return new MessageDto(message.Id, roomId, userId, userName, message.Text, message.SentAtUtc);
    }
}
