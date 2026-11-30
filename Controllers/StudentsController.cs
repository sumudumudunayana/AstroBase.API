using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ITrainingService _trainingService;
    private readonly ILearnerContext _learnerContext;

    public StudentsController(ITrainingService trainingService, ILearnerContext learnerContext)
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

        // Return empty Guid if unassigned; service returns 0 progress
        return Guid.Empty;
    }

    [HttpGet("me/progress")]
    [ProducesResponseType(typeof(LearnerProgressDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyProgress(CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        if (learnerId == Guid.Empty)
        {
            // Return initial 0% progress response for fresh or unassigned trainee
            return Ok(new LearnerProgressDto
            {
                LearnerId = Guid.Empty,
                TotalModules = 8,
                CompletedModules = 0,
                TotalLessons = 6,
                CompletedLessons = 0,
                OverallProgressPercent = 0.0,
                CurrentTrainingLevel = "Beginner / Foundation",
                ActiveModuleTitle = "ASTRONAUT FUNDAMENTALS",
                ActiveModuleProgressPercent = 0.0,
                TotalEstimatedMinutes = 180,
                CompletedMinutes = 0
            });
        }

        var progress = await _trainingService.GetLearnerProgressAsync(learnerId, ct);
        return Ok(progress);
    }

    [HttpGet("me/activity")]
    [ProducesResponseType(typeof(List<LearnerActivityDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyActivity(CancellationToken ct)
    {
        var learnerId = ResolveLearnerId();
        if (learnerId == Guid.Empty)
        {
            return Ok(new List<LearnerActivityDto>());
        }

        var activities = await _trainingService.GetLearnerActivityAsync(learnerId, ct);
        return Ok(activities);
    }
}

