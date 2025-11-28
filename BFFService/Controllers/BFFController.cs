using Microsoft.AspNetCore.Mvc;

namespace BFF.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BffController : ControllerBase
{
    private readonly IBffService _service;

    public BffController(IBffService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserDto user)
    {
        return Ok(await _service.RegisterAsync(user));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserDto user)
    {
        var result = await _service.LoginAsync(user);

        if (result == null)
            return Unauthorized("Invalid username or password");

        return Ok(result);
    }

    [HttpPost("start-game")]
    public async Task<IActionResult> StartGame(int userId)
    {
        return Ok(await _service.StartGameAsync(userId));
    }

    [HttpPost("guess")]
    public async Task<IActionResult> Guess([FromBody] GuessDto guess)
    {
        return Ok(await _service.MakeGuessAsync(guess));
    }
}
