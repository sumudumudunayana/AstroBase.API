using AstroBase.API.DTOs;

namespace AstroBase.API.Interfaces;

public interface ICrmService
{
    Task<CrmTrainingCenterStateDto> GetTrainingCenterStateAsync(string scenarioCode);
    Task<ExecuteCrmActionResponseDto> ExecuteActionAsync(ExecuteCrmActionRequestDto request);
    Task<CrmMissionDebriefDto> GenerateDebriefAsync(string scenarioCode);
}
