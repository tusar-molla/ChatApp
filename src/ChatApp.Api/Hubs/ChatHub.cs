using System.Security.Claims;
using ChatApp.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Api.Hubs;

[Authorize]
public class ChatHub(ChatService chat) : Hub
{
    public const string Path = "/hubs/chat";

    // Group membership is lost on reconnect, so the client must call this again.
    public async Task JoinRoom(int roomId)
    {
        if (!await chat.RoomExistsAsync(roomId, Context.ConnectionAborted))
            throw new HubException("Room not found.");

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(roomId));
    }

    public Task LeaveRoom(int roomId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(roomId));

    public async Task SendMessage(int roomId, string text)
    {
        var userId = Guid.Parse(Context.User!.FindFirstValue("sub")!);
        var userName = Context.User!.FindFirstValue("name")!;

        try
        {
            // Save first, then broadcast, so clients never see a message that was not stored.
            var message = await chat.SendAsync(roomId, userId, userName, text, Context.ConnectionAborted);
            await Clients.Group(GroupName(roomId)).SendAsync("ReceiveMessage", message);
        }
        catch (ArgumentException ex)
        {
            throw new HubException(ex.Message);
        }
    }

    private static string GroupName(int roomId) => $"room-{roomId}";
}
