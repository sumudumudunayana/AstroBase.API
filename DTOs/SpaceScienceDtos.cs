using System.Text.Json.Serialization;

namespace AstroBase.API.DTOs;

public class ExperimentVariableDto
{
    public string VariableId { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "INDEPENDENT"; // "INDEPENDENT", "DEPENDENT", "CONTROLLED"
    public string Value { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class ExperimentConditionDto
{
    public double GravityG { get; set; } = 0.0001; // 1.0 (Earth), 0.166 (Moon), 0.38 (Mars), 0.0001 (ISS microgravity)
    public double TemperatureC { get; set; } = 22.0;
    public double DurationHours { get; set; } = 72.0;
    public double RadiationMsvPerDay { get; set; } = 0.5;
    public string AtmosphereType { get; set; } = "ISS Standard (78% N2, 21% O2, 101.3 kPa)";
    public string LightingRegime { get; set; } = "16h Light / 8h Dark";
}

public class ScientificMeasurementDto
{
    public string MeasurementId { get; set; } = Guid.NewGuid().ToString();
    public int StepIndex { get; set; } = 0;
    public double TimestampHours { get; set; } = 0.0;
    public string ParameterName { get; set; } = string.Empty;
    public double Value { get; set; } = 0.0;
    public string Unit { get; set; } = string.Empty;
    public string ConditionLabel { get; set; } = "Microgravity (10^-4 g)";
    public bool IsAnomaly { get; set; } = false;
}

public class ExperimentObservationDto
{
    public string ObservationId { get; set; } = Guid.NewGuid().ToString();
    public double TimestampHours { get; set; } = 0.0;
    public string Category { get; set; } = "MORPHOLOGY"; // "MORPHOLOGY", "KINETICS", "CELLULAR", "DEFECT", "ANOMALY"
    public string Description { get; set; } = string.Empty;
    public string Significance { get; set; } = string.Empty;
}

public class StatisticalSummaryDto
{
    public string ParameterName { get; set; } = string.Empty;
    public double Mean { get; set; } = 0.0;
    public double StdDev { get; set; } = 0.0;
    public double Min { get; set; } = 0.0;
    public double Max { get; set; } = 0.0;
    public string Trend { get; set; } = "STEADY"; // "INCREASING", "DECREASING", "EXPONENTIAL", "OSCILLATING", "SATURATED"
    public int AnomalyCount { get; set; } = 0;
    public double DifferenceFromGroundPercent { get; set; } = 0.0;
}

public class ScientificExperimentDto
{
    public string ExperimentId { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = "CRYSTAL_GROWTH"; // "FLUID_PHYSICS", "CRYSTAL_GROWTH", "PLANT_BIOLOGY", "MICROBIAL_BEHAVIOR", "PLANETARY_SAMPLE"
    public string ResearchQuestion { get; set; } = string.Empty;
    public string Hypothesis { get; set; } = string.Empty;
    public List<ExperimentVariableDto> Variables { get; set; } = new();
    public ExperimentConditionDto Conditions { get; set; } = new();
    public List<string> Equipment { get; set; } = new();
    public string Status { get; set; } = "CONFIGURED"; // "CONFIGURED", "RUNNING", "COMPLETED", "FAILED"
    public double RunProgressPercent { get; set; } = 0.0;
    public List<ScientificMeasurementDto> Measurements { get; set; } = new();
    public List<ExperimentObservationDto> Observations { get; set; } = new();
    public string ResultsSummary { get; set; } = string.Empty;
    public List<StatisticalSummaryDto> StatisticalSummaries { get; set; } = new();
}

public class RunExperimentRequestDto
{
    public string ExperimentId { get; set; } = string.Empty;
    public string Type { get; set; } = "CRYSTAL_GROWTH";
    public string ResearchQuestion { get; set; } = string.Empty;
    public string Hypothesis { get; set; } = string.Empty;
    public List<ExperimentVariableDto> Variables { get; set; } = new();
    public ExperimentConditionDto Conditions { get; set; } = new();
    public List<string> Equipment { get; set; } = new();
}

public class RunExperimentResponseDto
{
    public string ExperimentId { get; set; } = string.Empty;
    public bool Success { get; set; } = true;
    public string Status { get; set; } = "COMPLETED";
    public List<ScientificMeasurementDto> Measurements { get; set; } = new();
    public List<ExperimentObservationDto> Observations { get; set; } = new();
    public List<StatisticalSummaryDto> StatisticalSummaries { get; set; } = new();
    public string ResultsSummary { get; set; } = string.Empty;
    public bool HypothesisSupported { get; set; } = true;
    public string ScientificSignificance { get; set; } = string.Empty;
    public List<string> ValidationNotes { get; set; } = new();
}

public class ScientificDataPointDto
{
    public double X { get; set; }
    public double Y { get; set; }
    public string Label { get; set; } = string.Empty;
    public bool IsAnomaly { get; set; } = false;
}

public class ScientificDatasetDto
{
    public string DatasetId { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "PROTEIN_CRYSTALLOGRAPHY";
    public string TargetEnvironment { get; set; } = "ISS Columbus Laboratory";
    public string Description { get; set; } = string.Empty;
    public string XAxisLabel { get; set; } = "Time (Hours)";
    public string YAxisLabel { get; set; } = "Value";
    public List<ScientificDataPointDto> GroundControlData { get; set; } = new();
    public List<ScientificDataPointDto> SpaceflightData { get; set; } = new();
    public List<StatisticalSummaryDto> Statistics { get; set; } = new();
}

public class ResearchReferenceDto
{
    public string CitationId { get; set; } = Guid.NewGuid().ToString();
    public string Authors { get; set; } = string.Empty;
    public int Year { get; set; } = 2024;
    public string Title { get; set; } = string.Empty;
    public string JournalOrSource { get; set; } = string.Empty;
    public string DoiOrUrl { get; set; } = string.Empty;
}

public class ResearchReportSectionDto
{
    public string SectionId { get; set; } = Guid.NewGuid().ToString();
    public string SectionKey { get; set; } = "OBJECTIVE"; // "TITLE", "OBJECTIVE", "BACKGROUND", "HYPOTHESIS", "METHODOLOGY", "CONDITIONS", "DATA", "RESULTS", "DISCUSSION", "LIMITATIONS", "CONCLUSION", "REFERENCES"
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int WordCount => string.IsNullOrWhiteSpace(Content) ? 0 : Content.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    public bool IsComplete => !string.IsNullOrWhiteSpace(Content) && Content.Length > 20;
}

public class ResearchReportDto
{
    public string ReportId { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = "Investigation of Lysozyme Crystallization Kinetics in ISS Microgravity";
    public string ExperimentId { get; set; } = string.Empty;
    public string AuthorLearnerId { get; set; } = "AstroBase Candidate";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public List<ResearchReportSectionDto> Sections { get; set; } = new();
    public List<ResearchReferenceDto> References { get; set; } = new();
    public bool IsSubmitted { get; set; } = false;
    public int Score { get; set; } = 0;
    public List<string> RubricFeedback { get; set; } = new();
}

public class SubmitReportRequestDto
{
    public string ReportId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ExperimentId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public List<ResearchReportSectionDto> Sections { get; set; } = new();
    public List<ResearchReferenceDto> References { get; set; } = new();
}

public class SubmitReportResponseDto
{
    public string ReportId { get; set; } = string.Empty;
    public bool IsApproved { get; set; } = true;
    public int Score { get; set; } = 92;
    public double Percentage { get; set; } = 92.0;
    public Dictionary<string, int> SectionScores { get; set; } = new();
    public List<string> EvaluationRubric { get; set; } = new();
    public List<string> Strengths { get; set; } = new();
    public List<string> SuggestedImprovements { get; set; } = new();
}

public class SpaceScienceTemplatesDto
{
    public List<ScientificExperimentDto> PreconfiguredExperiments { get; set; } = new();
    public List<ScientificDatasetDto> AvailableDatasets { get; set; } = new();
    public ResearchReportDto DefaultReportTemplate { get; set; } = new();
}
