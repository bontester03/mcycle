using CycleCare.Application.DTOs;
using CycleCare.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CycleCare.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/logs")]
public class LogsController : ControllerBase
{
    private readonly IDailyLogService _logs;
    public LogsController(IDailyLogService logs) => _logs = logs;

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DailyLogDto>> Update(Guid id, UpdateDailyLogRequest request, CancellationToken ct)
        => Ok(await _logs.UpdateLogAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _logs.DeleteLogAsync(id, ct);
        return NoContent();
    }
}
