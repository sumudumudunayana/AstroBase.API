using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/emergency")]
public class EmergencyController : ControllerBase
{
    private readonly IEmergencyService _emergencyService;
    private readonly ILearnerContext _learnerContext;

    public EmergencyController(IEmergencyService emergencyService, ILearnerContext learnerContext)
    {
        _emergencyService = emergencyService;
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

    [HttpGet("scenarios")]
    [ProducesResponseType(typeof(List<EmergencyScenarioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetScenarios(CancellationToken ct)
    {
        var scenarios = await _emergencyService.GetScenariosAsync(ct);
        return Ok(scenarios);
    }

    [HttpGet("scenarios/{scenarioId:guid}")]
    [ProducesResponseType(typeof(EmergencyScenarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetScenarioById(Guid scenarioId, CancellationToken ct)
    {
        var scenario = await _emergencyService.GetScenarioByIdAsync(scenarioId, ct);
        if (scenario == null)
        {
            return NotFound(new { message = $"Emergency scenario with ID '{scenarioId}' was not found." });
        }
        return Ok(scenario);
    }

    [HttpPost("scenarios/{scenarioId:guid}/start")]
    [ProducesResponseType(typeof(EmergencyScenarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartScenario(Guid scenarioId, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var scenario = await _emergencyService.StartScenarioAsync(scenarioId, learnerId, ct);
        return Ok(scenario);
    }

    [HttpPost("scenarios/{scenarioId:guid}/actions")]
    [ProducesResponseType(typeof(EmergencyActionResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExecuteAction(Guid scenarioId, [FromBody] EmergencyActionRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _emergencyService.ProcessActionAsync(scenarioId, learnerId, request, ct);
        return Ok(result);
    }

    [HttpPost("scenarios/{scenarioId:guid}/communication")]
    [ProducesResponseType(typeof(EmergencyCommMessageDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> SendCommunication(Guid scenarioId, [FromBody] EmergencyCommRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _emergencyService.SendCommunicationAsync(scenarioId, learnerId, request, ct);
        return Ok(result);
    }

    [HttpPost("scenarios/{scenarioId:guid}/complete")]
    [ProducesResponseType(typeof(EmergencyCompleteResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CompleteScenario(Guid scenarioId, [FromBody] EmergencyCompleteRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _emergencyService.CompleteScenarioAsync(scenarioId, learnerId, request, ct);
        return Ok(result);
    }
}
