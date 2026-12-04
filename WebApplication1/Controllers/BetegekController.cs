using Contracts;
using Microsoft.AspNetCore.Mvc;
using OrvosApi.Services;

namespace OrvosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BetegekController(IBetegService betegService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BetegDto>>> GetAll()
    {
        var betegek = await betegService.GetAllAsync();
        return Ok(betegek);
    }

    [HttpGet("{tajSzam}")]
    public async Task<ActionResult<BetegDto>> GetByTaj(string tajSzam)
    {
        var beteg = await betegService.GetByTajAsync(tajSzam);
        return Ok(beteg);
    }

    [HttpPost]
    public async Task<ActionResult<BetegDto>> Create([FromBody] CreateBetegRequestDto request)
    {
        var created = await betegService.CreateAsync(request);
        return CreatedAtAction(nameof(GetByTaj), new { tajSzam = created.TajSzam }, created);
    }

    [HttpPut("{tajSzam}")]
    public async Task<IActionResult> Update(string tajSzam, [FromBody] UpdateBetegRequestDto request)
    {
        await betegService.UpdateAsync(tajSzam, request);
        return NoContent();
    }

    [HttpDelete("{tajSzam}")]
    public async Task<IActionResult> Delete(string tajSzam)
    {
        await betegService.DeleteAsync(tajSzam);
        return NoContent();
    }
}