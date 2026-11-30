using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingController : ControllerBase
{
    private readonly ITrainingService _trainingService;
    private readonly ILearnerContext _learnerContext;

    public TrainingController(ITrainingService trainingService, ILearnerContext learnerContext)
    {
        _trainingService = trainingService;
        _learnerContext = learnerContext;
    }

    private Guid ResolveLearnerId()
    {
        if (_learnerContext.TryGetLearnerId(out var learnerId))
        {
            return learnerId;
        }
        return Guid.Empty;
    }

    [HttpGet("modules")]
    [ProducesResponseType(typeof(List<TrainingModuleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetModules(CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var modules = await _trainingService.GetModulesAsync(learnerId, ct);
        return Ok(modules);
    }

    [HttpGet("modules/{moduleId:guid}")]
    [ProducesResponseType(typeof(TrainingModuleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetModuleById(Guid moduleId, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var module = await _trainingService.GetModuleByIdAsync(moduleId, learnerId, ct);
        if (module == null) return NotFound(new { message = $"Module with ID '{moduleId}' was not found." });
        return Ok(module);
    }

    [HttpGet("modules/{moduleId:guid}/lessons")]
    [ProducesResponseType(typeof(List<LessonSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetModuleLessons(Guid moduleId, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var lessons = await _trainingService.GetLessonsByModuleIdAsync(moduleId, learnerId, ct);
        return Ok(lessons);
    }
}

