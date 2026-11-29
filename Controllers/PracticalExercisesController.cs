using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/practical-exercises")]
public class PracticalExercisesController : ControllerBase
{
    private readonly ITrainingService _trainingService;
    private readonly ILearnerContext _learnerContext;

    public PracticalExercisesController(ITrainingService trainingService, ILearnerContext learnerContext)
    {
        _trainingService = trainingService;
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

        return Guid.Empty;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PracticalExerciseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetExercises([FromQuery] Guid? moduleId, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var exercises = await _trainingService.GetPracticalExercisesAsync(moduleId, learnerId, ct);
        return Ok(exercises);
    }

    [HttpGet("{exerciseId:guid}")]
    [ProducesResponseType(typeof(PracticalExerciseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetExerciseById(Guid exerciseId, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var exercise = await _trainingService.GetPracticalExerciseByIdAsync(exerciseId, learnerId, ct);
        if (exercise == null)
        {
            return NotFound(new { message = $"Practical exercise with ID '{exerciseId}' was not found." });
        }
        return Ok(exercise);
    }

    [HttpPost("{exerciseId:guid}/start")]
    [ProducesResponseType(typeof(PracticalExerciseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartExercise(Guid exerciseId, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        var exercise = await _trainingService.GetPracticalExerciseByIdAsync(exerciseId, learnerId, ct);
        if (exercise == null)
        {
            return NotFound(new { message = $"Practical exercise with ID '{exerciseId}' was not found." });
        }
        return Ok(exercise);
    }

    [HttpPost("{exerciseId:guid}/submit")]
    [ProducesResponseType(typeof(SubmitExerciseResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitExercise(Guid exerciseId, [FromBody] SubmitExerciseRequestDto request, CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        if (learnerId == Guid.Empty)
        {
            return BadRequest(new { message = "X-Learner-Id header is required to submit a practical exercise." });
        }

        var result = await _trainingService.SubmitPracticalExerciseAsync(exerciseId, learnerId, request, ct);
        return Ok(result);
    }
}

