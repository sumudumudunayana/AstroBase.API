using System.Text.Json.Serialization;

namespace AstroBase.API.DTOs;

public class CrmCrewMemberDto
{
    public string CrewId { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = "COMMANDER"; // COMMANDER, PILOT, MISSION_SPECIALIST, FLIGHT_ENGINEER
    public string CallSign { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public double WorkloadHoursToday { get; set; } = 4.0;
    public double MaxWorkloadHours { get; set; } = 9.0;
    public int FatigueScore { get; set; } = 22; // 0 (Well rested) to 100 (Critically fatigued)
    public int StressLevel { get; set; } = 25; // 0 to 100
    public int MoraleScore { get; set; } = 85; // 0 to 100
    public string Status { get; set; } = "ON_DUTY"; // ON_DUTY, SCHEDULED_REST, SLEEP_CYCLE, OVERLOADED
    public List<string> CurrentTaskIds { get; set; } = new();
    public List<string> SkillBadges { get; set; } = new();
}

public class CrmTaskDto
{
    public string TaskId { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Phase { get; set; } = "LUNAR_SURFACE_OPS";
    public string RequiredRole { get; set; } = "ANY";
    public int EstimatedMinutes { get; set; } = 60;
    public string Priority { get; set; } = "HIGH"; // CRITICAL, HIGH, MEDIUM, ROUTINE
    public string? AssignedCrewId { get; set; }
    public string Status { get; set; } = "PENDING"; // PENDING, IN_PROGRESS, COMPLETED, BLOCKED
    public string? DependsOnTaskId { get; set; }
    public bool RequiresCrossCheck { get; set; } = true;
    public bool CrossCheckCompleted { get; set; } = false;
}

public class CrmCommunicationLogDto
{
    public string LogId { get; set; } = Guid.NewGuid().ToString();
    public double TimestampMetHours { get; set; } = 12.5;
    public string SenderRole { get; set; } = "COMMANDER";
    public string RecipientRole { get; set; } = "ALL_CREW";
    public string MessageText { get; set; } = string.Empty;
    public string Channel { get; set; } = "SPACE_TO_GROUND"; // INTERNAL_INTERCOM, SPACE_TO_GROUND, PRIVATE_MEDICAL
    public bool ReadBackConfirmed { get; set; } = true;
    public string CommunicationQuality { get; set; } = "CLEAR_CONCISE"; // CLEAR_CONCISE, AMBIGUOUS, OVERLOADED, INCOMPLETE
}

public class CrmDecisionOptionDto
{
    public string OptionId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = "LOW"; // LOW, MODERATE, HIGH, CRITICAL
    public int TimeRequiredMinutes { get; set; } = 15;
    public int SafetyImpactScore { get; set; } = 20; // -100 to +100
    public int TeamworkImpactScore { get; set; } = 15;
    public string ConsequenceOutcome { get; set; } = string.Empty;
    public string OperationalRationale { get; set; } = string.Empty;
}

public class CrmLeadershipScenarioDto
{
    public string ScenarioId { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string SituationContext { get; set; } = string.Empty;
    public string SubsystemAffected { get; set; } = "ECLSS";
    public string UrgencyLevel { get; set; } = "TIME_CRITICAL"; // TIME_CRITICAL, EXPEDIENT, ROUTINE
    public List<CrmDecisionOptionDto> AvailableOptions { get; set; } = new();
    public string RecommendedOptionId { get; set; } = string.Empty;
    public string CommanderGuidanceNote { get; set; } = string.Empty;
}

public class CrmDialogueChoiceDto
{
    public string ChoiceId { get; set; } = string.Empty;
    public string DialogueText { get; set; } = string.Empty;
    public string ApproachType { get; set; } = "COLLABORATIVE"; // COLLABORATIVE, COMPROMISING, ASSERTIVE_CONSTRUCTIVE, AGGRESSIVE, AVOIDANT
    public int DeescalationPoints { get; set; } = 25; // -20 to +30
    public string Feedback { get; set; } = string.Empty;
    public string NextDialogueState { get; set; } = "RESOLVED";
}

public class CrmConflictScenarioDto
{
    public string ConflictId { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string InitiatingCrewName { get; set; } = "Dr. Elena Rostova";
    public string InitiatingCrewRole { get; set; } = "FLIGHT_ENGINEER";
    public string TargetCrewName { get; set; } = "Marcus Vance";
    public string TargetCrewRole { get; set; } = "MISSION_SPECIALIST";
    public string UnderlyingRootCause { get; set; } = "Workload Imbalance & Equipment Access Contention";
    public string ScenarioDialogue { get; set; } = string.Empty;
    public List<CrmDialogueChoiceDto> Choices { get; set; } = new();
    public bool IsResolved { get; set; } = false;
    public string ResolutionSummary { get; set; } = string.Empty;
}

public class CrmSituationalTelemetryDto
{
    public string SubsystemName { get; set; } = "ECLSS_CABIN_AIR";
    public string ParameterName { get; set; } = "Cabin Oxygen Partial Pressure";
    public double Value { get; set; } = 21.0;
    public string Unit { get; set; } = "kPa";
    public double NormalMin { get; set; } = 19.5;
    public double NormalMax { get; set; } = 23.0;
    public string Trend { get; set; } = "STABLE"; // STABLE, DROPPING_FAST, INCREASING, OSCILLATING
    public bool IsAlertTriggered => Value < NormalMin || Value > NormalMax;
    public string Severity { get; set; } = "NOMINAL"; // NOMINAL, ADVISORY, CAUTION, WARNING
}

public class CrmMissionDebriefDto
{
    public string DebriefId { get; set; } = Guid.NewGuid().ToString();
    public string ScenarioCode { get; set; } = "LUNAR_EXPEDITION_CRM";
    public string MissionName { get; set; } = "Artemis Base Alpha Crew Operations";
    public int OverallScore { get; set; } = 88;
    public double Percentage { get; set; } = 88.0;
    public bool IsPassed { get; set; } = true;
    public int TeamCoordinationScore { get; set; } = 90;
    public int LeadershipUnderPressureScore { get; set; } = 85;
    public int SituationalAwarenessScore { get; set; } = 88;
    public int FatigueManagementScore { get; set; } = 92;
    public int ConflictResolutionScore { get; set; } = 86;
    public int DecisionMakingScore { get; set; } = 87;
    public List<string> KeyStrengths { get; set; } = new();
    public List<string> LessonsLearned { get; set; } = new();
    public List<string> RecommendedActionItems { get; set; } = new();
    public string FlightDirectorSummary { get; set; } = string.Empty;
}

public class ExecuteCrmActionRequestDto
{
    public string ScenarioId { get; set; } = "LUNAR_EXPEDITION_CRM";
    public string ActionType { get; set; } = "ASSIGN_TASK"; // ASSIGN_TASK, MAKE_DECISION, RESOLVE_CONFLICT, ADJUST_REST_SCHEDULE, VERIFY_CROSSCHECK
    public string? TargetId { get; set; } // TaskId, OptionId, ChoiceId, or CrewId
    public string? ParameterValue { get; set; }
    public string DecisionRationale { get; set; } = string.Empty;
}

public class ExecuteCrmActionResponseDto
{
    public bool Success { get; set; } = true;
    public string FeedbackMessage { get; set; } = string.Empty;
    public List<CrmCrewMemberDto> Crew { get; set; } = new();
    public List<CrmTaskDto> Tasks { get; set; } = new();
    public int ScoreDelta { get; set; } = 0;
    public int CurrentCumulativeScore { get; set; } = 85;
    public List<string> OperationalNotes { get; set; } = new();
    public bool IsMissionConcluded { get; set; } = false;
    public CrmMissionDebriefDto? FinalDebrief { get; set; }
}

public class CrmTrainingCenterStateDto
{
    public string ActiveScenarioCode { get; set; } = "LUNAR_EXPEDITION_CRM";
    public string MissionTitle { get; set; } = "Lunar Research Expedition – Crew Operations Challenge";
    public string TargetBody { get; set; } = "Moon";
    public double MissionElapsedTimeHours { get; set; } = 48.5;
    public List<CrmCrewMemberDto> CrewRoster { get; set; } = new();
    public List<CrmTaskDto> ActiveTasks { get; set; } = new();
    public List<CrmCommunicationLogDto> CommunicationFeed { get; set; } = new();
    public List<CrmSituationalTelemetryDto> SituationalTelemetry { get; set; } = new();
    public List<CrmLeadershipScenarioDto> ActiveLeadershipEvents { get; set; } = new();
    public List<CrmConflictScenarioDto> ActiveConflicts { get; set; } = new();
    public CrmMissionDebriefDto? LatestDebrief { get; set; }
}
