namespace AstroBase.API.DTOs;

public class EvaScenarioDto
{
    public Guid ScenarioId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Environment { get; set; } = "Low Earth Orbit (ISS Truss / Quest Airlock)";
    public string Briefing { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; } = 45;
    public double MaxTetherLengthMeters { get; set; } = 15.0;
    public List<string> Objectives { get; set; } = new();
    public List<string> RequiredTools { get; set; } = new();
    public EvaConsumablesDto InitialConsumables { get; set; } = new();
}

public class EvaConsumablesDto
{
    public double OxygenPercent { get; set; } = 100.0; // Illustrative training value
    public double BatteryPercent { get; set; } = 100.0;
    public double SuitPressureKpa { get; set; } = 29.6; // 4.3 psi nominal EMU
    public double Co2WashoutMmhg { get; set; } = 1.8;
    public double CoolingLoopTempC { get; set; } = 16.5;
}

public class EvaChecklistItemDto
{
    public string ItemId { get; set; } = string.Empty;
    public string Category { get; set; } = "SUIT_INTEGRITY";
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsMandatory { get; set; } = true;
    public bool IsVerified { get; set; }
}

public class EvaActionRequestDto
{
    public string ActionType { get; set; } = string.Empty; // "MOVE", "INSPECT_EQUIPMENT", "ATTACH_TETHER", "SELECT_TOOL", "EXECUTE_REPAIR", "RETURN_AIRLOCK"
    public double? PositionX { get; set; }
    public double? PositionY { get; set; }
    public double? PositionZ { get; set; }
    public string? SelectedTool { get; set; }
    public string? TargetObjectId { get; set; }
    public Dictionary<string, string> Parameters { get; set; } = new();
}

public class EvaActionResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public double CurrentOxygenPercent { get; set; }
    public double CurrentBatteryPercent { get; set; }
    public double CurrentTetherLengthMeters { get; set; }
    public double TetherTensionNewtons { get; set; }
    public string SafetyLevel { get; set; } = "NOMINAL"; // "NOMINAL", "CAUTION", "CRITICAL_WARNING"
    public List<string> ActiveWarnings { get; set; } = new();
    public List<string> CompletedObjectives { get; set; } = new();
    public bool IsReadyToEgress { get; set; }
    public bool IsMissionAccomplished { get; set; }
}

public class EvaCompleteRequestDto
{
    public List<string> VerifiedChecklistItems { get; set; } = new();
    public List<string> CompletedTasks { get; set; } = new();
    public string TrainingMode { get; set; } = "GUIDED"; // "GUIDED" or "INDEPENDENT"
    public Dictionary<string, string> OperatorDecisions { get; set; } = new();
}

public class EvaCompleteResponseDto
{
    public int Score { get; set; }
    public bool IsPassed { get; set; }
    public string CertificationStatus { get; set; } = "NOT_CERTIFIED";
    public List<string> CompletedObjectives { get; set; } = new();
    public List<string> SafetyViolations { get; set; } = new();
    public List<string> ImprovementRecommendations { get; set; } = new();
    public string FlightDirectorDebrief { get; set; } = string.Empty;
}

