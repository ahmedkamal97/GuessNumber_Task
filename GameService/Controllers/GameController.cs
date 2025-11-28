using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Game.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private readonly IGame _service;
    public GameController(IGame service)
    {
        _service = service;
    }

    [HttpPost("start")]
    public IActionResult StartGame(int userId)
    {
        _service.StartGame(userId);
        return Ok("Game started!");
    }

    [HttpPost("guess")]
    public async Task<IActionResult> MakeGuess([FromBody] GuessDto guess)
    {
        var result = await _service.MakeGuessAsync(guess);
        return Ok(result);
    }
}
