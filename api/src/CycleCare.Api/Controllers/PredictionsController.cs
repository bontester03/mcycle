using CycleCare.Application.DTOs;
using CycleCare.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CycleCare.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/predictions")]
public class PredictionsController : ControllerBase
{
    private readonly IPredictionService _predictions;
    public PredictionsController(IPredictionService predictions) => _predictions = predictions;

    [HttpGet]
    public async Task<ActionResult<PredictionDto>> Get(CancellationToken ct)
        => Ok(await _predictions.GetPredictionAsync(ct));
}
