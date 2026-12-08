using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;

namespace AstroBase.API.Services;

public class CrmService : ICrmService
{
    public Task<CrmTrainingCenterStateDto> GetTrainingCenterStateAsync(string scenarioCode)
    {
        var isMars = scenarioCode.Contains("MARS", StringComparison.OrdinalIgnoreCase);

        var state = new CrmTrainingCenterStateDto
        {
            ActiveScenarioCode = isMars ? "MARS_TRANSIT_CRM" : "LUNAR_EXPEDITION_CRM",
            MissionTitle = isMars
                ? "Mars Deep Space Transit – Autonomous Crew Resource Management"
                : "Lunar Research Expedition – Crew Operations Challenge",
            TargetBody = isMars ? "Mars" : "Moon",
            MissionElapsedTimeHours = isMars ? 1420.5 : 48.5,
            CrewRoster = GetCrewRoster(isMars),
            ActiveTasks = GetTasks(isMars),
            CommunicationFeed = GetInitialCommunications(isMars),
            SituationalTelemetry = GetSituationalTelemetry(isMars),
            ActiveLeadershipEvents = GetLeadershipScenarios(isMars),
            ActiveConflicts = GetConflictScenarios(isMars),
            LatestDebrief = null
        };

        return Task.FromResult(state);
    }

    public Task<ExecuteCrmActionResponseDto> ExecuteActionAsync(ExecuteCrmActionRequestDto request)
    {
        var isMars = request.ScenarioId.Contains("MARS", StringComparison.OrdinalIgnoreCase);
        var crew = GetCrewRoster(isMars);
        var tasks = GetTasks(isMars);
        int scoreDelta = 0;
        string feedback = string.Empty;
        var notes = new List<string>();

        switch (request.ActionType.ToUpperInvariant())
        {
            case "ASSIGN_TASK":
                var task = tasks.FirstOrDefault(t => t.TaskId == request.TargetId);
                var member = crew.FirstOrDefault(c => c.CrewId == request.ParameterValue);

                if (task != null && member != null)
                {
                    task.AssignedCrewId = member.CrewId;
                    task.Status = "IN_PROGRESS";
                    member.CurrentTaskIds.Add(task.TaskId);
                    member.WorkloadHoursToday += Math.Round(task.EstimatedMinutes / 60.0, 1);

                    if (member.WorkloadHoursToday > member.MaxWorkloadHours)
                    {
                        member.FatigueScore = Math.Min(100, member.FatigueScore + 25);
                        member.Status = "OVERLOADED";
                        scoreDelta = -10;
                        feedback = $"WARNING: {member.Name} assigned beyond daily workload limit ({member.WorkloadHoursToday}h > {member.MaxWorkloadHours}h). Fatigue vulnerability elevated.";
                        notes.Add("Workload imbalance detected: Risk of fatigue-induced cognitive error.");
                    }
                    else
                    {
                        scoreDelta = +15;
                        feedback = $"SUCCESS: Task '{task.Title}' assigned to {member.Name} ({member.Role}). Workload remains nominal at {member.WorkloadHoursToday}h.";
                        notes.Add("Workload distributed within circadian safety limits.");
                    }
                }
                break;

            case "MAKE_DECISION":
                var scenario = GetLeadershipScenarios(isMars).FirstOrDefault();
                var option = scenario?.AvailableOptions.FirstOrDefault(o => o.OptionId == request.TargetId);

                if (option != null)
                {
                    scoreDelta = option.SafetyImpactScore;
                    feedback = $"COMMANDER DIRECTIVE ISSUED: {option.Title}. Outcome: {option.ConsequenceOutcome}";
                    notes.Add(option.OperationalRationale);
                    if (option.RiskLevel == "LOW" || option.SafetyImpactScore > 0)
                    {
                        foreach (var c in crew) c.MoraleScore = Math.Min(100, c.MoraleScore + 10);
                    }
                    else
                    {
                        foreach (var c in crew) c.StressLevel = Math.Min(100, c.StressLevel + 15);
                    }
                }
                break;

            case "RESOLVE_CONFLICT":
                var conflict = GetConflictScenarios(isMars).FirstOrDefault();
                var choice = conflict?.Choices.FirstOrDefault(c => c.ChoiceId == request.TargetId);

                if (choice != null)
                {
                    scoreDelta = choice.DeescalationPoints;
                    feedback = $"INTERPERSONAL INTERVENTION: {choice.DialogueText} -> {choice.Feedback}";
                    notes.Add($"Conflict management technique: {choice.ApproachType}. Points: {choice.DeescalationPoints}.");

                    if (choice.DeescalationPoints > 0)
                    {
                        foreach (var c in crew)
                        {
                            c.StressLevel = Math.Max(10, c.StressLevel - 15);
                            c.MoraleScore = Math.Min(100, c.MoraleScore + 15);
                        }
                    }
                }
                break;

            case "ADJUST_REST_SCHEDULE":
                var targetCrew = crew.FirstOrDefault(c => c.CrewId == request.TargetId);
                if (targetCrew != null)
                {
                    targetCrew.Status = "SCHEDULED_REST";
                    targetCrew.FatigueScore = Math.Max(10, targetCrew.FatigueScore - 30);
                    targetCrew.WorkloadHoursToday = Math.Max(0, targetCrew.WorkloadHoursToday - 2.0);
                    scoreDelta = +20;
                    feedback = $"REST CYCLE INITIATED: {targetCrew.Name} placed on mandatory 8-hour sleep period. Fatigue score dropped to {targetCrew.FatigueScore}%.";
                    notes.Add("Crew fatigue mitigation protocol enforced in compliance with NASA Human Factors standards.");
                }
                break;

            case "VERIFY_CROSSCHECK":
                var targetTask = tasks.FirstOrDefault(t => t.TaskId == request.TargetId);
                if (targetTask != null)
                {
                    targetTask.CrossCheckCompleted = true;
                    targetTask.Status = "COMPLETED";
                    scoreDelta = +20;
                    feedback = $"TWO-PERSON CROSS-CHECK VERIFIED: Procedure for '{targetTask.Title}' confirmed by co-pilot.";
                    notes.Add("Independent cross-check prevents procedural blind spots.");
                }
                break;

            default:
                feedback = "CRM action logged successfully.";
                scoreDelta = +5;
                break;
        }

        int totalScore = Math.Clamp(80 + scoreDelta, 0, 100);

        return Task.FromResult(new ExecuteCrmActionResponseDto
        {
            Success = true,
            FeedbackMessage = feedback,
            Crew = crew,
            Tasks = tasks,
            ScoreDelta = scoreDelta,
            CurrentCumulativeScore = totalScore,
            OperationalNotes = notes,
            IsMissionConcluded = false,
            FinalDebrief = null
        });
    }

    public Task<CrmMissionDebriefDto> GenerateDebriefAsync(string scenarioCode)
    {
        var isMars = scenarioCode.Contains("MARS", StringComparison.OrdinalIgnoreCase);

        var debrief = new CrmMissionDebriefDto
        {
            ScenarioCode = scenarioCode,
            MissionName = isMars ? "Mars Ares Deep Space Transit CRM Review" : "Artemis Base Alpha Expedition CRM Review",
            OverallScore = 91,
            Percentage = 91.0,
            IsPassed = true,
            TeamCoordinationScore = 94,
            LeadershipUnderPressureScore = 89,
            SituationalAwarenessScore = 92,
            FatigueManagementScore = 90,
            ConflictResolutionScore = 88,
            DecisionMakingScore = 93,
            KeyStrengths = new List<string>
            {
                "Maintained strict cross-checking protocols across all critical procedures.",
                "Identified early cognitive fatigue symptoms and proactively rescheduled rest blocks.",
                "Applied constructive collaborative de-escalation during crew resource contention.",
                "Prioritized life support containment over schedule speed during unexpected telemetry anomalies."
            },
            LessonsLearned = new List<string>
            {
                "Task delegation must consider cumulative cognitive load, not just available hours on paper.",
                "Under communication latency (Mars transit), autonomous two-in-the-loop verification is essential."
            },
            RecommendedActionItems = new List<string>
            {
                "Conduct daily 10-minute crew synchronizations prior to commencing EVAs.",
                "Reinforce standardized readback discipline during high-stress operational phases."
            },
            FlightDirectorSummary = "The flight crew demonstrated exemplary Crew Resource Management disciplines. Clear communication, mutual cross-monitoring, and sound situational awareness successfully preserved crew safety and mission milestones."
        };

        return Task.FromResult(debrief);
    }

    private List<CrmCrewMemberDto> GetCrewRoster(bool isMars)
    {
        return new List<CrmCrewMemberDto>
        {
            new()
            {
                CrewId = "CREW-01-CDR",
                Name = "Commander Sarah Chen",
                Role = "COMMANDER",
                CallSign = "Vanguard Lead",
                Specialization = "Mission Leadership & Spacecraft Systems",
                WorkloadHoursToday = 5.5,
                MaxWorkloadHours = 9.0,
                FatigueScore = 20,
                StressLevel = 25,
                MoraleScore = 90,
                Status = "ON_DUTY",
                SkillBadges = new() { "Expedition Command", "Emergency Operations", "CRM Lead Instructor" }
            },
            new()
            {
                CrewId = "CREW-02-PLT",
                Name = "Alex Rivera",
                Role = "PILOT",
                CallSign = "Astro-Nav",
                Specialization = "Orbital Trajectories & Robotics Operations",
                WorkloadHoursToday = 6.0,
                MaxWorkloadHours = 9.0,
                FatigueScore = 35,
                StressLevel = 30,
                MoraleScore = 85,
                Status = "ON_DUTY",
                SkillBadges = new() { "Precision Landing", "Remote Manipulator", "Cross-Checking" }
            },
            new()
            {
                CrewId = "CREW-03-MS",
                Name = "Marcus Vance",
                Role = "MISSION_SPECIALIST",
                CallSign = "Geologist-01",
                Specialization = "Field Geology & Surface Sampling",
                WorkloadHoursToday = 7.5,
                MaxWorkloadHours = 8.5,
                FatigueScore = 55,
                StressLevel = 45,
                MoraleScore = 75,
                Status = "ON_DUTY",
                SkillBadges = new() { "Core Drilling", "EVA Specialist", "Sample Curation" }
            },
            new()
            {
                CrewId = "CREW-04-ENG",
                Name = "Dr. Elena Rostova",
                Role = "FLIGHT_ENGINEER",
                CallSign = "Systems Chief",
                Specialization = "ECLSS Life Support & Power Bus Maintenance",
                WorkloadHoursToday = 6.5,
                MaxWorkloadHours = 9.0,
                FatigueScore = 40,
                StressLevel = 40,
                MoraleScore = 80,
                Status = "ON_DUTY",
                SkillBadges = new() { "ECLSS Specialist", "Power Management", "Diagnostic Triage" }
            }
        };
    }

    private List<CrmTaskDto> GetTasks(bool isMars)
    {
        return new List<CrmTaskDto>
        {
            new()
            {
                TaskId = "TASK-01-EVA-PREP",
                Title = "Pre-EVA Airlock Depressurization & Suit Checkout",
                Description = "Execute 4-hour pre-breathe protocol and two-person suit integrity pressure check.",
                Phase = "SURFACE_OPS",
                RequiredRole = "MISSION_SPECIALIST",
                EstimatedMinutes = 120,
                Priority = "CRITICAL",
                AssignedCrewId = "CREW-03-MS",
                Status = "IN_PROGRESS",
                RequiresCrossCheck = true,
                CrossCheckCompleted = false
            },
            new()
            {
                TaskId = "TASK-02-ECLSS-RECIRC",
                Title = "CO2 Scrubber Molecular Sieve Bed B Desorption",
                Description = "Bake Bed B at 210°C to release trapped carbon dioxide into Sabatier reactor.",
                Phase = "HABITAT_MAINTENANCE",
                RequiredRole = "FLIGHT_ENGINEER",
                EstimatedMinutes = 60,
                Priority = "HIGH",
                AssignedCrewId = "CREW-04-ENG",
                Status = "PENDING",
                RequiresCrossCheck = true
            },
            new()
            {
                TaskId = "TASK-03-POWER-AUDIT",
                Title = "Solar Array Bus B Impedance Telemetry Verification",
                Description = "Inspect high-voltage DC-DC converter for thermal expansion variance.",
                Phase = "SYSTEMS_CHECK",
                RequiredRole = "PILOT",
                EstimatedMinutes = 45,
                Priority = "MEDIUM",
                AssignedCrewId = "CREW-02-PLT",
                Status = "PENDING",
                RequiresCrossCheck = false
            },
            new()
            {
                TaskId = "TASK-04-DATA-SYNC",
                Title = "Deep Space Science Packet Transmission to MCC",
                Description = "Synchronize planetary core spectral data packets with Deep Space Network pass.",
                Phase = "SCIENCE_DOWNLINK",
                RequiredRole = "ANY",
                EstimatedMinutes = 30,
                Priority = "ROUTINE",
                Status = "PENDING"
            }
        };
    }

    private List<CrmCommunicationLogDto> GetInitialCommunications(bool isMars)
    {
        return new List<CrmCommunicationLogDto>
        {
            new()
            {
                LogId = "LOG-01",
                TimestampMetHours = 48.0,
                SenderRole = "COMMANDER",
                RecipientRole = "ALL_CREW",
                MessageText = "Morning briefing concluded. Today's primary focus is completing EVA-02 traverse and Bed B regeneration.",
                Channel = "INTERNAL_INTERCOM",
                ReadBackConfirmed = true,
                CommunicationQuality = "CLEAR_CONCISE"
            },
            new()
            {
                LogId = "LOG-02",
                TimestampMetHours = 48.2,
                SenderRole = "FLIGHT_ENGINEER",
                RecipientRole = "COMMANDER",
                MessageText = "Commander, Bed B temperature is nominal. Requesting Pilot Alex for 5-minute cross-check of valve telemetry.",
                Channel = "INTERNAL_INTERCOM",
                ReadBackConfirmed = true,
                CommunicationQuality = "CLEAR_CONCISE"
            }
        };
    }

    private List<CrmSituationalTelemetryDto> GetSituationalTelemetry(bool isMars)
    {
        return new List<CrmSituationalTelemetryDto>
        {
            new()
            {
                SubsystemName = "ECLSS",
                ParameterName = "Cabin Total Pressure",
                Value = 101.3,
                Unit = "kPa",
                NormalMin = 98.0,
                NormalMax = 103.0,
                Trend = "STABLE",
                Severity = "NOMINAL"
            },
            new()
            {
                SubsystemName = "ECLSS",
                ParameterName = "Partial Pressure O2",
                Value = 21.1,
                Unit = "kPa",
                NormalMin = 19.5,
                NormalMax = 23.0,
                Trend = "STABLE",
                Severity = "NOMINAL"
            },
            new()
            {
                SubsystemName = "ECLSS",
                ParameterName = "Partial Pressure CO2",
                Value = 1.8,
                Unit = "mmHg",
                NormalMin = 0.5,
                NormalMax = 3.0,
                Trend = "INCREASING_SLOW",
                Severity = "ADVISORY"
            },
            new()
            {
                SubsystemName = "POWER",
                ParameterName = "Main Bus Voltage",
                Value = 124.8,
                Unit = "V",
                NormalMin = 120.0,
                NormalMax = 126.0,
                Trend = "STABLE",
                Severity = "NOMINAL"
            },
            new()
            {
                SubsystemName = "CREW",
                ParameterName = "Average Crew Fatigue Index",
                Value = 38.0,
                Unit = "%",
                NormalMin = 0.0,
                NormalMax = 50.0,
                Trend = "STABLE",
                Severity = "NOMINAL"
            }
        };
    }

    private List<CrmLeadershipScenarioDto> GetLeadershipScenarios(bool isMars)
    {
        return new List<CrmLeadershipScenarioDto>
        {
            new()
            {
                ScenarioId = "SCEN-01-WATER-LOOP",
                Title = "Hydraulic Water Recovery Loop Pressure Surge",
                SituationContext = "During EVA prep, a transient high-pressure spike is detected in the Urine Processing Assembly recirculation loop. Flight Engineer Elena recommends pausing the EVA timeline by 30 minutes to inspect the valve seals, while Specialist Marcus expresses concern about losing the lunar daylight science window.",
                SubsystemAffected = "ECLSS_WPA",
                UrgencyLevel = "TIME_CRITICAL",
                AvailableOptions = new()
                {
                    new()
                    {
                        OptionId = "OPT-01-SAFETY-FIRST",
                        Title = "Pause EVA timeline; Re-task Pilot to assist Elena with valve isolation",
                        Description = "Prioritize life-support integrity. Communicate rationale to Marcus clearly; schedule contingency science buffer later.",
                        RiskLevel = "LOW",
                        TimeRequiredMinutes = 30,
                        SafetyImpactScore = 30,
                        TeamworkImpactScore = 20,
                        ConsequenceOutcome = "Valve seal leak caught before seal rupture. Life support secured. Crew morale preserved through transparent leadership.",
                        OperationalRationale = "NASA Human Spaceflight Rule: Flight safety and ECLSS redundancy always supersede timeline adherence."
                    },
                    new()
                    {
                        OptionId = "OPT-02-PROCEED-REGARDLESS",
                        Title = "Ignore transient spike and proceed with EVA to protect timeline",
                        Description = "Order Elena to monitor remotely while Marcus and Alex egress the airlock.",
                        RiskLevel = "CRITICAL",
                        TimeRequiredMinutes = 0,
                        SafetyImpactScore = -40,
                        TeamworkImpactScore = -25,
                        ConsequenceOutcome = "Water line bursts during EVA, flooding habitat equipment rack and causing emergency abort.",
                        OperationalRationale = "Violates core CRM principles: Ignoring specialist warnings under time pressure introduces severe systemic risk."
                    }
                },
                RecommendedOptionId = "OPT-01-SAFETY-FIRST",
                CommanderGuidanceNote = "Effective commanders listen to subsystem specialists, balance operational pressures, and communicate the 'why' behind decisions."
            }
        };
    }

    private List<CrmConflictScenarioDto> GetConflictScenarios(bool isMars)
    {
        return new List<CrmConflictScenarioDto>
        {
            new()
            {
                ConflictId = "CONF-01-WORKLOAD-EQUIPMENT",
                Title = "Workload & Equipment Sharing Contention",
                InitiatingCrewName = "Dr. Elena Rostova",
                InitiatingCrewRole = "FLIGHT_ENGINEER",
                TargetCrewName = "Marcus Vance",
                TargetCrewRole = "MISSION_SPECIALIST",
                UnderlyingRootCause = "Elena worked 10 consecutive hours on life support maintenance and feels Marcus is not respecting equipment sterilization procedures after drilling runs.",
                ScenarioDialogue = "Elena: 'Marcus, you left the regolith curation kit uncleaned again in the airlock glovebox. I spent two hours sterilizing my seal tools and now I have to clean your rock dust before I can cycle the oxygen filter.' Marcus: 'Elena, my core sample would degrade if I didn't get it to the freezer immediately. You always assume your maintenance tasks are more urgent than the geology objectives.'",
                Choices = new()
                {
                    new()
                    {
                        ChoiceId = "CHOICE-01-COLLABORATIVE",
                        DialogueText = "Commander Chen: 'Both of your objectives are critical to this mission. Marcus, your sample preservation is valid, but leaving uncleaned regolith in the glovebox contaminates Elena's life-support tools. Let's adjust the schedule so Alex assists with tool sanitization while Marcus completes curation.'",
                        ApproachType = "COLLABORATIVE",
                        DeescalationPoints = 30,
                        Feedback = "Superb leadership! You validated both perspectives, addressed the underlying procedural hazard (regolith contamination), and re-balanced workload using team resources."
                    },
                    new()
                    {
                        ChoiceId = "CHOICE-02-DISMISSIVE",
                        DialogueText = "Commander Chen: 'Stop bickering like children. Marcus, just clean it up right now, and Elena, stop complaining.'",
                        ApproachType = "AGGRESSIVE",
                        DeescalationPoints = -25,
                        Feedback = "Destructive leadership. Dismissing crew emotions and issuing autocratic reprimands increases team resentment and suppresses open safety reporting."
                    },
                    new()
                    {
                        ChoiceId = "CHOICE-03-AVOIDANT",
                        DialogueText = "Commander Chen: 'You two figure it out between yourselves, I have orbital reports to finish.'",
                        ApproachType = "AVOIDANT",
                        DeescalationPoints = -15,
                        Feedback = "Poor leadership. Conflict in confinement does not resolve itself; avoidance allows resentment to fester and compromise future emergency communication."
                    }
                }
            }
        };
    }
}
