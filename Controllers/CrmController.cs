using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/crm")]
public class CrmController : ControllerBase
{
    private readonly ICrmService _crmService;
    private readonly ILogger<CrmController> _logger;

    public CrmController(ICrmService crmService, ILogger<CrmController> logger)
    {
        _crmService = crmService;
        _logger = logger;
    }

    [HttpGet("state")]
    public async Task<ActionResult<CrmTrainingCenterStateDto>> GetState([FromQuery] string scenarioCode = "LUNAR_EXPEDITION_CRM")
    {
        try
        {
            var state = await _crmService.GetTrainingCenterStateAsync(scenarioCode);
            return Ok(state);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load CRM training center state for {Scenario}", scenarioCode);
            return StatusCode(500, "Internal error retrieving CRM training center state");
        }
    }

    [HttpPost("action")]
    public async Task<ActionResult<ExecuteCrmActionResponseDto>> ExecuteAction([FromBody] ExecuteCrmActionRequestDto request)
    {
        try
        {
            var result = await _crmService.ExecuteActionAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to execute CRM operational action: {ActionType}", request.ActionType);
            return StatusCode(500, "Internal error executing CRM operational action");
        }
    }

    [HttpGet("debrief")]
    public async Task<ActionResult<CrmMissionDebriefDto>> GetDebrief([FromQuery] string scenarioCode = "LUNAR_EXPEDITION_CRM")
    {
        try
        {
            var debrief = await _crmService.GenerateDebriefAsync(scenarioCode);
            return Ok(debrief);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate CRM mission debrief for {Scenario}", scenarioCode);
            return StatusCode(500, "Internal error generating mission debriefing");
        }
    }
}
