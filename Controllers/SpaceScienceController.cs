using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/space-science")]
public class SpaceScienceController : ControllerBase
{
    private readonly ISpaceScienceService _scienceService;
    private readonly ILogger<SpaceScienceController> _logger;

    public SpaceScienceController(ISpaceScienceService scienceService, ILogger<SpaceScienceController> logger)
    {
        _scienceService = scienceService;
        _logger = logger;
    }

    [HttpGet("templates")]
    public async Task<ActionResult<SpaceScienceTemplatesDto>> GetTemplates()
    {
        try
        {
            var templates = await _scienceService.GetTemplatesAsync();
            return Ok(templates);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load space science templates");
            return StatusCode(500, "Internal error loading science laboratory templates");
        }
    }

    [HttpGet("experiments/{type}")]
    public async Task<ActionResult<ScientificExperimentDto>> GetExperimentTemplate(string type)
    {
        try
        {
            var exp = await _scienceService.GetExperimentTemplateAsync(type);
            return Ok(exp);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load experiment template for {Type}", type);
            return StatusCode(500, "Internal error retrieving experiment template");
        }
    }

    [HttpPost("experiments/run")]
    public async Task<ActionResult<RunExperimentResponseDto>> RunExperiment([FromBody] RunExperimentRequestDto request)
    {
        try
        {
            var response = await _scienceService.RunExperimentSimulationAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to run experiment simulation for {Type}", request.Type);
            return StatusCode(500, "Internal error executing scientific experiment simulation");
        }
    }

    [HttpGet("datasets/{datasetId}")]
    public async Task<ActionResult<ScientificDatasetDto>> GetDataset(string datasetId)
    {
        try
        {
            var dataset = await _scienceService.GetDatasetAsync(datasetId);
            return Ok(dataset);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load dataset {Id}", datasetId);
            return StatusCode(500, "Internal error retrieving scientific dataset");
        }
    }

    [HttpPost("reports/submit")]
    public async Task<ActionResult<SubmitReportResponseDto>> SubmitReport([FromBody] SubmitReportRequestDto request)
    {
        try
        {
            var evaluation = await _scienceService.EvaluateAndSubmitReportAsync(request);
            return Ok(evaluation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to evaluate scientific research report");
            return StatusCode(500, "Internal error evaluating research report");
        }
    }
}
