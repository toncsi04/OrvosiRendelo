using Contracts;
using Microsoft.AspNetCore.Mvc;
using OrvosApi.Services;

namespace OrvosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VizsgalatokController(IVizsgalatService vizsgalatService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<VizsgalatDto>>> GetAll()
    {
        var vizsgalatok = await vizsgalatService.GetAllAsync();
        return Ok(vizsgalatok);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VizsgalatDto>> GetById(Guid id)
    {
        var vizsgalat = await vizsgalatService.GetByIdAsync(id);
        return Ok(vizsgalat);
    }

    [HttpPost]
    public async Task<ActionResult<VizsgalatDto>> Create([FromBody] CreateVizsgalatRequestDto request)
    {
        var created = await vizsgalatService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateVizsgalatRequestDto request)
    {
        await vizsgalatService.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await vizsgalatService.DeleteAsync(id);
        return NoContent();
    }
}