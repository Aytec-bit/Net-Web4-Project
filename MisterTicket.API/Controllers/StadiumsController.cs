using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MisterTicket.Application.DTOs.Stadium;
using MisterTicket.Application.Interfaces;

namespace MisterTicket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StadiumsController : ControllerBase
{
    private readonly IStadiumService _stadiumService;

    public StadiumsController(IStadiumService stadiumService)
    {
        _stadiumService = stadiumService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<StadiumDto>>> GetAllStadiums()
    {
        var stadiums = await _stadiumService.GetAllStadiumsAsync();
        return Ok(stadiums);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<StadiumDto>> GetStadium(int id)
    {
        var stadium = await _stadiumService.GetStadiumByIdAsync(id);
        if (stadium == null)
            return NotFound(new { message = "Stade non trouvé" });

        return Ok(stadium);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<StadiumDto>> CreateStadium([FromBody] CreateStadiumDto createStadiumDto)
    {
        var stadium = await _stadiumService.CreateStadiumAsync(createStadiumDto);
        return CreatedAtAction(nameof(GetStadium), new { id = stadium.Id }, stadium);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<StadiumDto>> UpdateStadium(int id, [FromBody] CreateStadiumDto updateStadiumDto)
    {
        var stadium = await _stadiumService.UpdateStadiumAsync(id, updateStadiumDto);
        if (stadium == null)
            return NotFound(new { message = "Stade non trouvé" });

        return Ok(stadium);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteStadium(int id)
    {
        try
        {
            var success = await _stadiumService.DeleteStadiumAsync(id);
            if (!success)
                return NotFound(new { message = "Stade non trouvé" });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}