using ChatApp.Application.DTOs;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin")]
public class AdminController(IUserRepository users) : ControllerBase
{
    [HttpGet("users")]
    public Task<IReadOnlyList<UserDto>> Users(int page = 1, int pageSize = 20, CancellationToken ct = default) =>
        users.ListAsync(Math.Clamp(page, 1, 100_000), Math.Clamp(pageSize, 1, 100), ct);
}
