using AstroBase.API.DTOs;

namespace AstroBase.API.Interfaces;

public interface IEvaService
{
    Task<List<EvaScenarioDto>> GetScenariosAsync(CancellationToken ct = default);
    Task<EvaScenarioDto?> GetScenarioByIdAsync(Guid scenarioId, CancellationToken ct = default);
    Task<List<EvaChecklistItemDto>> GetScenarioChecklistAsync(Guid scenarioId, CancellationToken ct = default);
    Task<EvaActionResponseDto> ProcessActionAsync(Guid scenarioId, Guid learnerId, EvaActionRequestDto request, CancellationToken ct = default);
    Task<EvaCompleteResponseDto> CompleteScenarioAsync(Guid scenarioId, Guid learnerId, EvaCompleteRequestDto request, CancellationToken ct = default);
}

