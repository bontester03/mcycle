using CycleCare.Application.DTOs;
using CycleCare.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CycleCare.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/cycles")]
public class CyclesController : ControllerBase
{
    private readonly ICycleService _cycles;
    private readonly IDailyLogService _logs;

    public CyclesController(ICycleService cycles, IDailyLogService logs)
    {
        _cycles = cycles;
        _logs = logs;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CycleDto>>> GetAll(CancellationToken ct)
        => Ok(await _cycles.GetCyclesAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CycleDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _cycles.GetCycleAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<CycleDto>> Create(CreateCycleRequest request, CancellationToken ct)
    {
        var cycle = await _cycles.CreateCycleAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = cycle.Id }, cycle);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CycleDto>> Update(Guid id, UpdateCycleRequest request, CancellationToken ct)
        => Ok(await _cycles.UpdateCycleAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _cycles.DeleteCycleAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/logs")]
    public async Task<ActionResult<DailyLogDto>> AddLog(Guid id, CreateDailyLogRequest request, CancellationToken ct)
        => Ok(await _logs.AddLogAsync(id, request, ct));
}
