using ChatApp.Application.DTOs;
using ChatApp.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/rooms")]
public class RoomsController(ChatService chat) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<RoomDto>> List(CancellationToken ct) => chat.ListRoomsAsync(ct);

    [HttpGet("{roomId:int}/messages")]
    public Task<IReadOnlyList<MessageDto>> Messages(int roomId, long? beforeId, int take = 50, CancellationToken ct = default) =>
        chat.GetMessagesAsync(roomId, beforeId, take, ct);
}
