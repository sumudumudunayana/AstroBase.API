using AstroBase.API.DTOs;

namespace AstroBase.API.Interfaces;

public interface IEmergencyService
{
    Task<List<EmergencyScenarioDto>> GetScenariosAsync(CancellationToken ct = default);
    Task<EmergencyScenarioDto?> GetScenarioByIdAsync(Guid scenarioId, CancellationToken ct = default);
    Task<EmergencyScenarioDto> StartScenarioAsync(Guid scenarioId, Guid learnerId, CancellationToken ct = default);
    Task<EmergencyActionResponseDto> ProcessActionAsync(Guid scenarioId, Guid learnerId, EmergencyActionRequestDto request, CancellationToken ct = default);
    Task<EmergencyCommMessageDto> SendCommunicationAsync(Guid scenarioId, Guid learnerId, EmergencyCommRequestDto request, CancellationToken ct = default);
    Task<EmergencyCompleteResponseDto> CompleteScenarioAsync(Guid scenarioId, Guid learnerId, EmergencyCompleteRequestDto request, CancellationToken ct = default);
}
