using AstroBase.API.DTOs;

namespace AstroBase.API.Interfaces;

public interface ISpaceScienceService
{
    Task<SpaceScienceTemplatesDto> GetTemplatesAsync();
    Task<ScientificExperimentDto> GetExperimentTemplateAsync(string experimentType);
    Task<RunExperimentResponseDto> RunExperimentSimulationAsync(RunExperimentRequestDto request);
    Task<ScientificDatasetDto> GetDatasetAsync(string datasetId);
    Task<SubmitReportResponseDto> EvaluateAndSubmitReportAsync(SubmitReportRequestDto request);
}
