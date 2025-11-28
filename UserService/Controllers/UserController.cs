using Guess.Data.DTOs;
using Guess.Data.Models;
using Microsoft.AspNetCore.Mvc;

namespace User.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _service;
    public UserController(IUserService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserDto user)
    {
        var result = await _service.RegisterAsync(user);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserDto user)
    {
        var result = await _service.LoginAsync(user);
        if (result.IsSuccess)
            return Ok(new { IsSuccess=result.IsSuccess,  UserId=result.UserId });
        return Unauthorized();
    }
}
