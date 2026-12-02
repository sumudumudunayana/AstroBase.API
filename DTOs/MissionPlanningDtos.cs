using System.Text.Json.Serialization;

namespace AstroBase.API.DTOs;

public class MissionObjectiveDto
{
    public string ObjectiveId { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "PRIMARY"; // "PRIMARY", "SECONDARY", "OPPORTUNISTIC"
    public string Description { get; set; } = string.Empty;
    public string SuccessCriterion { get; set; } = string.Empty;
    public bool IsMandatory { get; set; } = true;
    public bool IsAchieved { get; set; } = false;
    public double WeightPercent { get; set; } = 25.0;
}

public class MissionConstraintDto
{
    public string ConstraintId { get; set; } = Guid.NewGuid().ToString();
    public string Type { get; set; } = "TECHNICAL"; // "TECHNICAL", "RESOURCE", "SAFETY", "ENVIRONMENTAL"
    public string Description { get; set; } = string.Empty;
    public string LimitValue { get; set; } = string.Empty;
    public bool IsHardConstraint { get; set; } = true;
}

public class MissionTimelineTaskDto
{
    public string TaskId { get; set; } = Guid.NewGuid().ToString();
    public string Phase { get; set; } = "SURFACE_OPS"; // "PRE_LAUNCH", "LAUNCH_TRANSIT", "ORBITAL_INSERTION", "SURFACE_OPS", "RETURN_TRANSIT"
    public string Title { get; set; } = string.Empty;
    public int StartMinute { get; set; } = 0;
    public int DurationMinutes { get; set; } = 60;
    public List<string> DependsOnTaskIds { get; set; } = new();
    public string AssignedCrewRole { get; set; } = "COMMANDER"; // "COMMANDER", "PILOT", "SCIENCE_SPECIALIST", "FLIGHT_ENGINEER"
    public bool HasConflict { get; set; } = false;
    public string? ConflictDescription { get; set; }
    public string Status { get; set; } = "PENDING"; // "PENDING", "ACTIVE", "COMPLETED", "DELAYED"
}

public class CrewMemberProfileDto
{
    public string CrewId { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = "COMMANDER";
    public string Specialization { get; set; } = string.Empty;
    public int MaxWorkloadHoursPerSol { get; set; } = 8;
    public double AssignedWorkloadHours { get; set; } = 0.0;
    public string BackupCrewId { get; set; } = string.Empty;
    public string BackupCrewName { get; set; } = string.Empty;
    public List<string> Certifications { get; set; } = new();
    public string HealthStatus { get; set; } = "NOMINAL";
}

public class ResourceAllocationDto
{
    public string ResourceType { get; set; } = "OXYGEN"; // "OXYGEN", "WATER", "FOOD_RATIONS", "BATTERY_ENERGY_KWH", "PROPULSION_DELTA_V"
    public string Unit { get; set; } = "kg";
    public double TotalAvailable { get; set; } = 100.0;
    public double PlannedAllocation { get; set; } = 75.0;
    public double EmergencyReserve { get; set; } = 25.0;
    public double EstimatedConsumptionRatePerHour { get; set; } = 0.035;
    public double MinRequiredReservePercent { get; set; } = 20.0;
    public bool IsReserveViolated => (TotalAvailable - PlannedAllocation) < EmergencyReserve;
}

public class MissionRiskDto
{
    public string RiskId { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "TECHNICAL"; // "TECHNICAL", "ENVIRONMENTAL", "HUMAN_HEALTH", "RESOURCE"
    public int Likelihood { get; set; } = 3; // 1 to 5
    public int Consequence { get; set; } = 4; // 1 to 5
    public int RiskScore => Likelihood * Consequence; // 1 to 25
    public string Priority => RiskScore >= 15 ? "CRITICAL" : RiskScore >= 8 ? "MODERATE" : "LOW";
    public string MitigationStrategy { get; set; } = string.Empty;
    public string ContingencyPlan { get; set; } = string.Empty;
    public bool HasMitigationPlan => !string.IsNullOrWhiteSpace(MitigationStrategy);
    public string Status { get; set; } = "IDENTIFIED"; // "IDENTIFIED", "MITIGATED", "ACCEPTED", "CLOSED"
}

public class MissionCommsMessageDto
{
    public string MessageId { get; set; } = Guid.NewGuid().ToString();
    public string Sender { get; set; } = "FLIGHT_DIRECTOR"; // "FLIGHT_DIRECTOR", "CAPCOM", "COMMANDER", "SCIENCE_SPECIALIST"
    public string Recipient { get; set; } = "CREW";
    public string Priority { get; set; } = "ROUTINE"; // "ROUTINE", "PRIORITY", "EMERGENCY"
    public string Subject { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;
    public double SimulatedDelaySeconds { get; set; } = 1.3; // 1.3s for Moon, 180s+ for Mars
    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsReadBackConfirmed { get; set; } = false;
}

public class MissionPlanDto
{
    public Guid PlanId { get; set; } = Guid.NewGuid();
    public string MissionCode { get; set; } = "ARTEMIS-PLAN-06";
    public string Title { get; set; } = "Lunar South Pole Expedition Plan";
    public string TargetDestination { get; set; } = "Moon"; // "Moon", "Mars"
    public string BriefingSummary { get; set; } = string.Empty;
    public string Status { get; set; } = "DRAFT"; // "DRAFT", "VALIDATED", "APPROVED_FOR_FLIGHT", "ACTIVE", "COMPLETED"
    public int ReadinessScore { get; set; } = 0; // 0 to 100
    public List<MissionObjectiveDto> Objectives { get; set; } = new();
    public List<MissionConstraintDto> Constraints { get; set; } = new();
    public List<MissionTimelineTaskDto> TimelineTasks { get; set; } = new();
    public List<CrewMemberProfileDto> CrewAssignments { get; set; } = new();
    public List<ResourceAllocationDto> ResourceAllocations { get; set; } = new();
    public List<MissionRiskDto> RiskRegister { get; set; } = new();
    public List<MissionCommsMessageDto> CommsLog { get; set; } = new();
}

public class ValidatePlanRequestDto
{
    public Guid PlanId { get; set; }
    public List<MissionObjectiveDto> Objectives { get; set; } = new();
    public List<MissionTimelineTaskDto> TimelineTasks { get; set; } = new();
    public List<CrewMemberProfileDto> CrewAssignments { get; set; } = new();
    public List<ResourceAllocationDto> ResourceAllocations { get; set; } = new();
    public List<MissionRiskDto> RiskRegister { get; set; } = new();
}

public class ValidatePlanResponseDto
{
    public bool IsFlightReady { get; set; }
    public int ReadinessScore { get; set; }
    public List<string> ValidationErrors { get; set; } = new();
    public List<string> ValidationWarnings { get; set; } = new();
    public List<string> ApprovedElements { get; set; } = new();
    public string FlightDirectorRemarks { get; set; } = string.Empty;
}

public class MissionControlTelemetryDto
{
    public string MissionId { get; set; } = string.Empty;
    public string TargetBody { get; set; } = "Moon";
    public string MissionPhase { get; set; } = "LUNAR_SURFACE_EVA_01";
    public double MetHours { get; set; } = 74.5; // Mission Elapsed Time (MET)
    public double CabinPressureKpa { get; set; } = 101.3;
    public double CabinO2Percent { get; set; } = 21.0;
    public double PowerDrawKilowatts { get; set; } = 8.4;
    public double BatteryReservePercent { get; set; } = 92.0;
    public double WaterRemainingLiters { get; set; } = 412.0;
    public double DeltaVRemainingMps { get; set; } = 1840.0;
    public string CommsLinkStatus { get; set; } = "DSN_GOLDSTONE_ACTIVE";
    public double CommsLatencySeconds { get; set; } = 1.3;
    public string AnomalyAlert { get; set; } = "NONE";
    public string GoNoGoStatus { get; set; } = "GO";
}

public class MissionControlActionRequestDto
{
    public string ActionType { get; set; } = "GO_POLL"; // "GO_POLL", "RESOLVE_ANOMALY", "REALLOCATE_RESOURCE", "DISPATCH_COMM", "ADVANCE_PHASE"
    public string Parameter { get; set; } = string.Empty;
    public string DecisionRationale { get; set; } = string.Empty;
}

public class MissionControlActionResponseDto
{
    public bool Success { get; set; }
    public string FeedbackMessage { get; set; } = string.Empty;
    public MissionControlTelemetryDto Telemetry { get; set; } = new();
    public List<string> CompletedSteps { get; set; } = new();
    public bool IsMissionConcluded { get; set; }
}

public class MissionControlCompleteRequestDto
{
    public string MissionId { get; set; } = string.Empty;
    public string FlightLogSummary { get; set; } = string.Empty;
    public List<string> CompletedObjectives { get; set; } = new();
    public int AnomaliesResolved { get; set; } = 1;
}

public class MissionControlCompleteResponseDto
{
    public int OverallScore { get; set; }
    public bool IsPassed { get; set; }
    public string CertificationTitle { get; set; } = "FLIGHT_OPERATIONS_DIRECTOR_TIER_1";
    public int OperationalDisciplineScore { get; set; }
    public int TimelineAccuracyScore { get; set; }
    public int ResourceConservationScore { get; set; }
    public int RiskMitigationScore { get; set; }
    public string FlightDirectorDebrief { get; set; } = string.Empty;
    public List<string> Commendations { get; set; } = new();
    public List<string> ImprovementRecommendations { get; set; } = new();
    public DateTime CertifiedAtUtc { get; set; } = DateTime.UtcNow;
}
