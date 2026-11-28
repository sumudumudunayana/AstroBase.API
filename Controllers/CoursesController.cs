using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ITrainingService _trainingService;

    public CoursesController(ITrainingService trainingService)
    {
        _trainingService = trainingService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<CourseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCourses(CancellationToken ct)
    {
        var courses = await _trainingService.GetCoursesAsync(ct);
        return Ok(courses);
    }

    [HttpGet("{courseId:guid}")]
    [ProducesResponseType(typeof(CourseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCourseById(Guid courseId, CancellationToken ct)
    {
        var course = await _trainingService.GetCourseByIdAsync(courseId, ct);
        if (course == null) return NotFound(new { message = $"Course with ID '{courseId}' was not found." });
        return Ok(course);
    }
}

