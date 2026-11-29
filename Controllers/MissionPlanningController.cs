using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/mission-planning")]
public class MissionPlanningController : ControllerBase
{
    private readonly IMissionPlanningService _planningService;
    private readonly ILearnerContext _learnerContext;

    public MissionPlanningController(IMissionPlanningService planningService, ILearnerContext learnerContext)
    {
        _planningService = planningService;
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

    [HttpGet("default-plan")]
    [ProducesResponseType(typeof(MissionPlanDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDefaultPlan([FromQuery] string targetBody = "Moon", CancellationToken ct = default)
    {
        var plan = await _planningService.GetDefaultPlanAsync(targetBody, ct);
        return Ok(plan);
    }

    [HttpGet("plans")]
    [ProducesResponseType(typeof(List<MissionPlanDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPlans(CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var plans = await _planningService.GetPlansAsync(learnerId, ct);
        return Ok(plans);
    }

    [HttpGet("plans/{planId}")]
    [ProducesResponseType(typeof(MissionPlanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPlanById(Guid planId, CancellationToken ct)
    {
        var plan = await _planningService.GetPlanByIdAsync(planId, ct);
        if (plan == null) return NotFound(new { message = $"Plan {planId} not found." });
        return Ok(plan);
    }

    [HttpPost("plans")]
    [ProducesResponseType(typeof(MissionPlanDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> SavePlan([FromBody] MissionPlanDto plan, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var saved = await _planningService.SavePlanAsync(learnerId, plan, ct);
        return Ok(saved);
    }

    [HttpPost("validate-plan")]
    [ProducesResponseType(typeof(ValidatePlanResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ValidatePlan([FromBody] ValidatePlanRequestDto request, CancellationToken ct)
    {
        var result = await _planningService.ValidatePlanAsync(request, ct);
        return Ok(result);
    }

    [HttpGet("simulation/{scenarioId}")]
    [ProducesResponseType(typeof(MissionControlTelemetryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSimulationTelemetry(string scenarioId, CancellationToken ct)
    {
        var telem = await _planningService.GetMissionControlSimulationAsync(scenarioId, ct);
        return Ok(telem);
    }

    [HttpPost("simulation/{scenarioId}/action")]
    [ProducesResponseType(typeof(MissionControlActionResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExecuteSimulationAction(string scenarioId, [FromBody] MissionControlActionRequestDto action, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _planningService.ExecuteMissionControlActionAsync(scenarioId, learnerId, action, ct);
        return Ok(result);
    }

    [HttpPost("simulation/complete")]
    [ProducesResponseType(typeof(MissionControlCompleteResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CompleteSimulation([FromBody] MissionControlCompleteRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _planningService.CompleteMissionControlSimulationAsync(learnerId, request, ct);
        return Ok(result);
    }
}
