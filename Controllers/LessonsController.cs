using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LessonsController : ControllerBase
{
    private readonly ITrainingService _trainingService;
    private readonly ILearnerContext _learnerContext;

    public LessonsController(ITrainingService trainingService, ILearnerContext learnerContext)
    {
        _trainingService = trainingService;
        _learnerContext = learnerContext;
    }

    private bool EnsureLearnerId(out Guid learnerId, out IActionResult? badRequest)
    {
        if (_learnerContext.TryGetLearnerId(out learnerId) && learnerId != Guid.Empty)
        {
            badRequest = null;
            return true;
        }

        // Check if query string has learnerId as fallback
        if (Request.Query.TryGetValue("learnerId", out var qv) && Guid.TryParse(qv.FirstOrDefault(), out learnerId))
        {
            badRequest = null;
            return true;
        }

        badRequest = BadRequest(new
        {
            status = "Error",
            message = "A valid 'X-Learner-Id' header containing a GUID is required for personalized learner actions."
        });
        return false;
    }

    [HttpGet("{lessonId:guid}")]
    [ProducesResponseType(typeof(LessonDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLessonById(Guid lessonId, CancellationToken ct)
    {
        _learnerContext.TryGetLearnerId(out var learnerId);
        var lesson = await _trainingService.GetLessonByIdAsync(lessonId, learnerId, ct);
        if (lesson == null) return NotFound(new { message = $"Lesson with ID '{lessonId}' was not found." });
        return Ok(lesson);
    }

    [HttpGet("{lessonId:guid}/quiz")]
    [ProducesResponseType(typeof(List<AssessmentQuestionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLessonQuiz(Guid lessonId, CancellationToken ct)
    {
        var questions = await _trainingService.GetLessonQuizAsync(lessonId, ct);
        return Ok(questions);
    }

    [HttpPost("{lessonId:guid}/start")]
    [ProducesResponseType(typeof(LessonSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartLesson(Guid lessonId, CancellationToken ct)
    {
        if (!EnsureLearnerId(out var learnerId, out var badResult))
        {
            return badResult!;
        }

        var result = await _trainingService.StartLessonAsync(lessonId, learnerId, ct);
        if (result == null) return NotFound(new { message = $"Lesson with ID '{lessonId}' was not found." });
        return Ok(result);
    }

    [HttpPost("{lessonId:guid}/complete")]
    [ProducesResponseType(typeof(LessonSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompleteLesson(Guid lessonId, CancellationToken ct)
    {
        if (!EnsureLearnerId(out var learnerId, out var badResult))
        {
            return badResult!;
        }

        var result = await _trainingService.CompleteLessonAsync(lessonId, learnerId, ct);
        if (result == null) return NotFound(new { message = $"Lesson with ID '{lessonId}' was not found." });
        return Ok(result);
    }

    [HttpPost("{lessonId:guid}/quiz/submit")]
    [ProducesResponseType(typeof(SubmitQuizResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitQuiz(Guid lessonId, [FromBody] SubmitQuizRequestDto request, CancellationToken ct)
    {
        if (!EnsureLearnerId(out var learnerId, out var badResult))
        {
            return badResult!;
        }

        var result = await _trainingService.SubmitQuizAsync(lessonId, learnerId, request, ct);
        return Ok(result);
    }
}

