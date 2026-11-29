using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/planetary")]
public class PlanetaryController : ControllerBase
{
    private readonly IPlanetaryService _planetaryService;
    private readonly ILearnerContext _learnerContext;

    public PlanetaryController(IPlanetaryService planetaryService, ILearnerContext learnerContext)
    {
        _planetaryService = planetaryService;
        _learnerContext = learnerContext;
    }

    private Guid ResolveLearnerId()
    {
        if (_learnerContext.TryGetLearnerId(out var learnerId) && learnerId != Guid.Empty)
        {
            return learnerId;
        }

        if (Request.Query.TryGetValue("learnerId", out var qv) && Guid.TryParse(qv.FirstOrDefault(), out var queryLearnerId))
        {
            return queryLearnerId;
        }

        return Guid.Parse("00000000-0000-0000-0000-000000000001");
    }

    [HttpGet("environments")]
    [ProducesResponseType(typeof(List<PlanetaryEnvironmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEnvironments(CancellationToken ct)
    {
        var envs = await _planetaryService.GetEnvironmentsAsync(ct);
        return Ok(envs);
    }

    [HttpGet("missions")]
    [ProducesResponseType(typeof(List<PlanetaryMissionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMissions(CancellationToken ct)
    {
        var missions = await _planetaryService.GetMissionsAsync(ct);
        return Ok(missions);
    }

    [HttpGet("missions/{missionId:guid}")]
    [ProducesResponseType(typeof(PlanetaryMissionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMissionById(Guid missionId, CancellationToken ct)
    {
        var mission = await _planetaryService.GetMissionByIdAsync(missionId, ct);
        if (mission == null)
        {
            return NotFound(new { message = $"Planetary mission with ID '{missionId}' was not found." });
        }
        return Ok(mission);
    }

    [HttpPost("missions/{missionId:guid}/start")]
    [ProducesResponseType(typeof(PlanetaryMissionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartMission(Guid missionId, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var mission = await _planetaryService.StartMissionAsync(missionId, learnerId, ct);
        return Ok(mission);
    }

    [HttpPost("missions/{missionId:guid}/rover-action")]
    [ProducesResponseType(typeof(RoverActionResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExecuteRoverAction(Guid missionId, [FromBody] RoverActionRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _planetaryService.ProcessRoverActionAsync(missionId, learnerId, request, ct);
        return Ok(result);
    }

    [HttpPost("missions/{missionId:guid}/sample-action")]
    [ProducesResponseType(typeof(SampleActionResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExecuteSampleAction(Guid missionId, [FromBody] SampleActionRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _planetaryService.ProcessSampleActionAsync(missionId, learnerId, request, ct);
        return Ok(result);
    }

    [HttpPost("missions/{missionId:guid}/landing-site-evaluate")]
    [ProducesResponseType(typeof(LandingSiteEvaluateResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> EvaluateLandingSite(Guid missionId, [FromBody] LandingSiteEvaluateRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _planetaryService.EvaluateLandingSiteAsync(missionId, learnerId, request, ct);
        return Ok(result);
    }

    [HttpPost("missions/{missionId:guid}/complete")]
    [ProducesResponseType(typeof(PlanetaryMissionCompleteResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CompleteMission(Guid missionId, [FromBody] PlanetaryMissionCompleteRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _planetaryService.CompleteMissionAsync(missionId, learnerId, request, ct);
        return Ok(result);
    }
}
