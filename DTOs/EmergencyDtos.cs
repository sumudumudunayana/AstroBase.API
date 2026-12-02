namespace AstroBase.API.DTOs;

public class EmergencyScenarioDto
{
    public Guid ScenarioId { get; set; }
    public string ScenarioCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string EmergencyType { get; set; } = "PRESSURE_LOSS"; // "PRESSURE_LOSS", "OXYGEN_LEAK", "FIRE_SMOKE", "RADIATION_EVENT", "EQUIPMENT_MALFUNCTION", "MEDICAL_EMERGENCY", "EMERGENCY_EVACUATION"
    public string Severity { get; set; } = "CRITICAL"; // "CAUTION", "WARNING", "CRITICAL", "CATASTROPHIC"
    public string Location { get; set; } = "Module Node 2 (Harmony)";
    public string Briefing { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; } = 30;
    public double TimeLimitSeconds { get; set; } = 300.0;
    public List<string> Objectives { get; set; } = new();
    public List<string> AvailableActions { get; set; } = new();
    public EmergencyEnvironmentDto Environment { get; set; } = new();
    public EmergencySystemStatusDto SystemStatus { get; set; } = new();
    public List<EmergencyCrewStatusDto> CrewStatus { get; set; } = new();
    public List<EmergencyCommMessageDto> CommHistory { get; set; } = new();
}

public class EmergencyEnvironmentDto
{
    public double CabinPressureKpa { get; set; } = 101.3; // Nominal 101.3 kPa
    public double OxygenPercent { get; set; } = 20.9;     // Nominal 20.9%
    public double Co2PartialPressureMmhg { get; set; } = 2.0; // Nominal < 3.0 mmHg
    public double TemperatureC { get; set; } = 21.5;      // Nominal 21.0 - 24.0 C
    public double SmokeObscurationPercent { get; set; } = 0.0; // Nominal 0%
    public double RadiationDoseRateMicroSvHr { get; set; } = 22.0; // Nominal ~20-30 uSv/h
    public string CompartmentIntegrity { get; set; } = "SEALED"; // "SEALED", "DECOMPRESSING", "VENTING", "ISOLATED", "BREACHED"
    public string PressureTrend { get; set; } = "STABLE"; // "STABLE", "FALLING_FAST", "FALLING_SLOW", "RECOVERING"
}

public class EmergencySystemStatusDto
{
    public bool MasterAlarmActive { get; set; } = true;
    public bool MasterAlarmSilenced { get; set; } = false;
    public bool VentilationActive { get; set; } = true;
    public bool FireExtinguisherDischarged { get; set; } = false;
    public bool IsolationHatchClosed { get; set; } = false;
    public bool MainBusPowerNominal { get; set; } = true;
    public bool BackupPowerActive { get; set; } = false;
    public bool CoolingLoopNominal { get; set; } = true;
    public bool StormShelterConfigured { get; set; } = false;
    public bool ToxicScrubberActive { get; set; } = false;
    public bool EvacuationVehicleReady { get; set; } = false;
    public string WarningMessage { get; set; } = string.Empty;
}

public class EmergencyCrewStatusDto
{
    public string CrewMemberId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = "Astronaut";
    public int HeartRateBpm { get; set; } = 82;
    public double SpO2Percent { get; set; } = 98.0;
    public bool MaskEquipped { get; set; } = false;
    public string Location { get; set; } = "Node 2";
    public string MedicalCondition { get; set; } = "NOMINAL"; // "NOMINAL", "ELEVATED_HEART_RATE", "HYPOXIC", "SMOKE_INHALATION", "DCS_SYMPTOMS", "UNCONSCIOUS"
}

public class EmergencyCommMessageDto
{
    public string MessageId { get; set; } = Guid.NewGuid().ToString();
    public string Sender { get; set; } = "CAPCOM"; // "CREW", "CAPCOM", "FLIGHT_DIRECTOR", "FLIGHT_SURGEON", "AUTOMATED_SAFETY"
    public string Channel { get; set; } = "SPACE_TO_GROUND_1";
    public string Text { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}

public class EmergencyCommRequestDto
{
    public string MessageText { get; set; } = string.Empty;
    public string TargetRecipient { get; set; } = "CAPCOM"; // "CAPCOM", "FLIGHT_SURGEON", "CREW"
}

public class EmergencyActionRequestDto
{
    public string ActionCode { get; set; } = string.Empty; // e.g. "SILENCE_ALARM", "DON_MASK", "SEAL_HATCH", "SHUTDOWN_VENTILATION", "DISCHARGE_EXTINGUISHER", "START_TOXIC_SCRUB", "SWITCH_POWER_BUS", "DIVERT_COOLING", "ADMINISTER_HIGH_O2", "STOW_WATER_WALLS", "TRANSFER_EVAC_VEHICLE", "COMMENCE_UNDOCK"
    public string? TargetSubsystem { get; set; }
    public string? Compartment { get; set; }
    public Dictionary<string, string> Parameters { get; set; } = new();
}

public class EmergencyActionResponseDto
{
    public bool Success { get; set; }
    public string FeedbackMessage { get; set; } = string.Empty;
    public string HazardRate { get; set; } = "STABLE"; // "CRITICAL", "ESCALATING", "STABILIZING", "STABLE"
    public EmergencyEnvironmentDto Environment { get; set; } = new();
    public EmergencySystemStatusDto SystemStatus { get; set; } = new();
    public List<EmergencyCrewStatusDto> CrewStatus { get; set; } = new();
    public List<string> ActiveAlarms { get; set; } = new();
    public List<string> CompletedObjectives { get; set; } = new();
    public bool IsResolved { get; set; }
    public bool IsFailed { get; set; }
    public string? FailureReason { get; set; }
}

public class EmergencyCompleteRequestDto
{
    public List<string> ExecutedChecklistItems { get; set; } = new();
    public bool EvacuationUndocked { get; set; }
    public Dictionary<string, string> CrewDecisions { get; set; } = new();
}

public class EmergencyCompleteResponseDto
{
    public int Score { get; set; }
    public bool IsPassed { get; set; }
    public string EmergencyCertification { get; set; } = "EMERGENCY_SPECIALIST_TIER_1";
    public double ElapsedSeconds { get; set; }
    public int ProtocolAdherencePercent { get; set; }
    public int CrewSurvivalScore { get; set; }
    public List<string> CompletedObjectives { get; set; } = new();
    public List<string> SafetyViolations { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
    public string FlightDirectorDebrief { get; set; } = string.Empty;
}
