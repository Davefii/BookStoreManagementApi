using ApplicationLayer.DTOs.Common;
using ApplicationLayer.DTOs.Users;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[Controller]")]
public class UsersController(IUserService users) : ControllerBase
{
    [HttpGet("ListUsers" ,Name = "GetAllUsers")]
    public async Task<ActionResult<PagedResult<UserDto>>> GetAll([FromQuery] UserQuery query, CancellationToken ct)
        => Ok(await users.GetAllAsync(query, ct));

    [HttpGet("GetUserByID{id:int}", Name = "GetUserById")]
    public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken ct)
        => Ok(await users.GetByIdAsync(id, ct));

    [HttpPost("CreateUser", Name = "CreateUser")]
    public async Task<ActionResult<UserDto>> Create(CreateUserRequest request, CancellationToken ct)
    {
        var created = await users.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("UpdateUser{id:int}", Name = "UpdateUser")]
    public async Task<ActionResult<UserDto>> Update(int id, UpdateUserRequest request, CancellationToken ct)
        => Ok(await users.UpdateAsync(id, request, ct));

    [HttpPut("UpdatePassword{id:int}", Name = "UpdatePassword")]
    public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request, CancellationToken ct)
    {
        await users.ResetPasswordAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("DeleteUser{id:int}", Name = "DeleteUser")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        await users.DeactivateAsync(id, ct);
        return NoContent();
    }
}