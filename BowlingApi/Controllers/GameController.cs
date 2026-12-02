using BowlingApi.DTO;
using BowlingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BowlingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private readonly IGameService _games;

    public GameController(IGameService games)
    {
        _games = games;
    }

    // POST api/game/start
    [HttpPost("start")]
    public async Task<IActionResult> Start([FromBody] RegisterPlayersRequest request, CancellationToken ct)
    {
        try
        {
            var response = await _games.StartAsync(request, ct);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}