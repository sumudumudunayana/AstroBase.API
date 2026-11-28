using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/eva")]
public class EvaController : ControllerBase
{
    private readonly IEvaService _evaService;
    private readonly ILearnerContext _learnerContext;

    public EvaController(IEvaService evaService, ILearnerContext learnerContext)
    {
        _evaService = evaService;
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
    [ProducesResponseType(typeof(List<EvaScenarioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetScenarios(CancellationToken ct)
    {
        var scenarios = await _evaService.GetScenariosAsync(ct);
        return Ok(scenarios);
    }

    [HttpGet("scenarios/{scenarioId:guid}")]
    [ProducesResponseType(typeof(EvaScenarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetScenarioById(Guid scenarioId, CancellationToken ct)
    {
        var scenario = await _evaService.GetScenarioByIdAsync(scenarioId, ct);
        if (scenario == null)
        {
            return NotFound(new { message = $"EVA Scenario with ID '{scenarioId}' was not found." });
        }
        return Ok(scenario);
    }

    [HttpGet("scenarios/{scenarioId:guid}/checklist")]
    [ProducesResponseType(typeof(List<EvaChecklistItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetScenarioChecklist(Guid scenarioId, CancellationToken ct)
    {
        var checklist = await _evaService.GetScenarioChecklistAsync(scenarioId, ct);
        return Ok(checklist);
    }

    [HttpPost("scenarios/{scenarioId:guid}/start")]
    [ProducesResponseType(typeof(EvaScenarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartScenario(Guid scenarioId, CancellationToken ct)
    {
        var scenario = await _evaService.GetScenarioByIdAsync(scenarioId, ct);
        if (scenario == null)
        {
            return NotFound(new { message = $"EVA Scenario with ID '{scenarioId}' was not found." });
        }
        return Ok(scenario);
    }

    [HttpPost("scenarios/{scenarioId:guid}/actions")]
    [ProducesResponseType(typeof(EvaActionResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExecuteAction(Guid scenarioId, [FromBody] EvaActionRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _evaService.ProcessActionAsync(scenarioId, learnerId, request, ct);
        return Ok(result);
    }

    [HttpPost("scenarios/{scenarioId:guid}/complete")]
    [ProducesResponseType(typeof(EvaCompleteResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CompleteScenario(Guid scenarioId, [FromBody] EvaCompleteRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var result = await _evaService.CompleteScenarioAsync(scenarioId, learnerId, request, ct);
        return Ok(result);
    }
}

