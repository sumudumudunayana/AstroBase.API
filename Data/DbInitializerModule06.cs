using System.Text.Json;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Data;

public static class DbInitializerModule06
{
    public static readonly Guid Module06Id = Guid.Parse("60606060-6060-6060-6060-606060606060");

    public static async Task SeedModule06Async(ApplicationDbContext context, Guid courseId)
    {
        var existingModule = await context.TrainingModules
            .Include(m => m.Lessons)
                .ThenInclude(l => l.Sections)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.QuizQuestions)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.PracticalExercises)
            .FirstOrDefaultAsync(m => m.ModuleNumber == 6 && m.CourseId == courseId);

        if (existingModule == null)
        {
            var module06 = new TrainingModule
            {
                TrainingModuleId = Module06Id,
                CourseId = courseId,
                ModuleNumber = 6,
                Title = "MISSION PLANNING & OPERATIONS",
                Description = "Teach students how space missions are planned, organized, coordinated, and executed. Master mission objectives, operational timelines, crew responsibilities, communication, resources, and risk management.",
                Difficulty = "Intermediate / Advanced Operations",
                EstimatedDurationMinutes = 420,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow,
                Lessons = CreateModule06Lessons()
            };

            context.TrainingModules.Add(module06);
            await context.SaveChangesAsync();
        }
        else
        {
            if (existingModule.Lessons.Count < 7)
            {
                var existingLessons = existingModule.Lessons.ToList();
                context.Lessons.RemoveRange(existingLessons);
                await context.SaveChangesAsync();

                var lessons = CreateModule06Lessons();
                foreach (var l in lessons)
                {
                    l.TrainingModuleId = existingModule.TrainingModuleId;
                    context.Lessons.Add(l);
                }
                await context.SaveChangesAsync();
            }
        }
    }

    private static List<Lesson> CreateModule06Lessons()
    {
        return new List<Lesson>
        {
            CreateLesson01(),
            CreateLesson02(),
            CreateLesson03(),
            CreateLesson04(),
            CreateLesson05(),
            CreateLesson06(),
            CreateLesson07()
        };
    }

    private static Lesson CreateLesson01()
    {
        var lessonId = Guid.Parse("60606060-6060-6060-6060-606060606001");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module06Id,
            LessonNumber = 1,
            Title = "Mission Objectives and Constraints",
            Description = "Define space mission scope, primary vs. secondary objectives, quantifiable success criteria, technical and resource boundaries, and crew safety balances.",
            Content = "Explore how aerospace missions are scoped, defining mandatory requirements versus opportunistic science, balancing risk against scientific yield.",
            EstimatedDurationMinutes = 60,
            SortOrder = 1,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Space Mission Scoping & Definitions",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### NASA Systems Engineering Fundamentals
A space mission is a focused operational campaign designed to achieve specific scientific, exploration, or technological goals within defined temporal, financial, and physical constraints. Every mission begins with a Statement of Objectives (SOO) establishing what must be achieved versus what is desirable."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Primary vs. Secondary Objectives",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Hierarchy of Objectives
- **Primary Objectives**: Mandatory achievements without which the flight is classified as a mission failure (e.g., lunar touchdown, crew return, sample collection).
- **Secondary Objectives**: Value-adding science and engineering tests executed only when primary goals and consumable margins are securely met (e.g., secondary rover traverses, opportunistic asteroid flybys).
- **Success Criteria**: Quantifiable, verifiable metrics (e.g., 'Return >= 15 kg of lunar regolith' rather than 'Collect rocks')."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Mission Constraints & Flight Rules",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Engineering Boundaries
1. **Delta-V & Mass Budget**: Payload cannot exceed the rocket stage launch mass envelope.
2. **Consumables & Power**: ECLSS oxygen, water, and battery reserves.
3. **Walk-Back Constraint**: Surface crew must never traverse farther from the lander/hab than their suit life-support walk-back duration minus a 45-minute contingency buffer."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "In aerospace mission planning, what defines a 'Primary Objective'?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "A mandatory goal essential to declaring the mission an overall success",
                        "An optional test performed only if extra fuel remains",
                        "Any public relations or outreach broadcast from orbit",
                        "A maintenance task scheduled during post-flight quarantine"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Primary objectives are mandatory mission requirements without which the expedition cannot be deemed a success."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why must mission success criteria be formulated with quantifiable metrics?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To ensure clear, verifiable confirmation of objective completion during Flight Director debrief",
                        "To make the mission timeline as short as possible",
                        "To eliminate the need for secondary objectives",
                        "To allow astronauts to bypass spacesuit pressure checks"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Quantifiable criteria (e.g., 'extract >= 2 core samples', 'maintain >= 10 kW continuous power') enable unambiguous operational verification."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "Under NASA lunar EVA flight rules, what is the 'Walk-Back Constraint'?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Crew must never traverse farther than their remaining suit consumables can support walking back, with a 45-minute safety margin",
                        "Astronauts must walk backwards when descending crater rims to avoid falling",
                        "The distance astronauts can run in zero gravity without tether cables",
                        "A restriction that prohibits rovers from driving during the lunar night"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The walk-back rule ensures crew can safely return to the habitat on foot in case of a rover breakdown with a minimum 45-minute life-support reserve."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("60606060-6060-6060-6060-606060606101"),
                    LessonId = lessonId,
                    ExerciseNumber = 1,
                    Title = "LAB 01 – Mission Objective Planning",
                    Scenario = "Configure a simulated Moon or Mars expedition. Define primary and secondary objectives, establish verifiable success criteria, and enforce hard walk-back safety constraints.",
                    LearningObjective = "Distinguish primary from secondary objectives and formulate measurable mission requirements.",
                    InitialConditions = "{\"targetDestination\": \"Moon\", \"plannedObjectives\": []}",
                    AvailableActions = "[\"ADD_PRIMARY_OBJECTIVE\", \"ADD_SECONDARY_OBJECTIVE\", \"ENFORCE_WALKBACK_CONSTRAINT\", \"VALIDATE_SCOPE\"]",
                    EvaluationCriteria = "{\"minPrimaryObjectives\": 2, \"hasQuantifiableCriteria\": true, \"walkbackMarginBufferMinutes\": 45}",
                    SortOrder = 1
                }
            }
        };
    }

    private static Lesson CreateLesson02()
    {
        var lessonId = Guid.Parse("60606060-6060-6060-6060-606060606002");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module06Id,
            LessonNumber = 2,
            Title = "Mission Timeline Planning",
            Description = "Construct operational flight timelines, schedule mission phases, map task dependencies, and calculate schedule buffers for contingency recovery.",
            Content = "Master the critical path method (CPM) for spaceflight: mapping pre-launch, trans-injection burns, orbital rendezvous, surface EVAs, and contingency buffers.",
            EstimatedDurationMinutes = 60,
            SortOrder = 2,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Flight Phases & Critical Path Analysis",
                    SectionType = "core_concept",
                    SortOrder = 1,
                    Content = @"### Operational Flight Sequences
Every space mission is divided into distinct operational phases: Pre-Launch, Ascent & Insertion, Trans-Trajectory Cruise, Proximity Operations, Surface Stay, and Return Re-entry. The **Critical Path** is the sequence of dependent tasks that directly determines total mission duration."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Task Dependencies & Scheduling Conflicts",
                    SectionType = "procedures",
                    SortOrder = 2,
                    Content = @"### Dependency Logic
- **Finish-to-Start (FS)**: Task B cannot begin until Task A completes (e.g., Cannot begin Lunar Descent until Descent Orbit Insertion burn is verified).
- **Buffer Allocation**: Standard flight operations require a minimum 15-20% time buffer on complex EVAs to recover from unexpected stuck bolts, comms dropouts, or suit warnings."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "In spaceflight operations, what is a 'Critical Path'?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "The longest sequence of dependent tasks that determines the minimum total mission duration",
                        "The direct emergency abort escape route taken by astronauts",
                        "The physical corridor connecting the airlock to the laboratory module",
                        "A radio channel reserved exclusively for medical emergencies"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The Critical Path identifies all sequence tasks where any delay will directly delay the entire mission milestone."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why do flight planners incorporate operational time buffers into EVA timelines?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To absorb unforeseen delays such as stuck hatches or telemetry dropouts without violating suit consumable limits",
                        "To give astronauts extra leisure time during spacewalks",
                        "To allow ground control to turn off solar panels during lunch",
                        "To decrease the amount of training required by crew"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Time buffers ensure minor mechanical or procedural delays do not cascade into mission aborts or compromise life-support reserves."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "Which of the following represents a Finish-to-Start (FS) dependency?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Trans-Earth Injection burn cannot commence until lunar ascent and orbital rendezvous are completed",
                        "Astronauts eating breakfast while sleeping in their berths",
                        "Radio antennas tracking both Earth and Moon simultaneously",
                        "Solar arrays rotating continuously during an eclipse"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Trans-Earth Injection requires previous orbital rendezvous and docking to be completely finished before the ignition burn can commence."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("60606060-6060-6060-6060-606060606102"),
                    LessonId = lessonId,
                    ExerciseNumber = 2,
                    Title = "LAB 02 – Mission Timeline Challenge",
                    Scenario = "Sequence an operational flight timeline across 6 phases. Resolve overlapping scheduling conflicts, link task dependencies, and maintain contingency buffers.",
                    LearningObjective = "Map task dependencies, eliminate scheduling conflicts, and allocate operational buffers.",
                    InitialConditions = "{\"phasesScheduled\": 4, \"conflictsDetected\": 2}",
                    AvailableActions = "[\"SEQUENCE_TASKS\", \"LINK_DEPENDENCIES\", \"RESOLVE_CONFLICTS\", \"ADD_CONTINGENCY_BUFFER\"]",
                    EvaluationCriteria = "{\"zeroConflicts\": true, \"bufferPercentMin\": 15, \"dependencyOrderValid\": true}",
                    SortOrder = 2
                }
            }
        };
    }

    private static Lesson CreateLesson03()
    {
        var lessonId = Guid.Parse("60606060-6060-6060-6060-606060606003");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module06Id,
            LessonNumber = 3,
            Title = "Crew Task Assignments",
            Description = "Assign crew responsibilities across Commander, Pilot, Science Specialist, and Flight Engineer roles while balancing workload fatigue limits and backup redundancies.",
            Content = "Explore crew resource management (CRM), workload hour allocations, role accountability, cross-training certification, and backup assignment strategies.",
            EstimatedDurationMinutes = 60,
            SortOrder = 3,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Crew Roles & Command Hierarchy",
                    SectionType = "core_concept",
                    SortOrder = 1,
                    Content = @"### Core Crew Architecture
- **Commander (CDR)**: Ultimate operational authority, safety decision-maker, docking and landing command.
- **Pilot (CMP/LMP)**: Spacecraft systems operator, trajectory burns, GNC navigation, and orbital maneuvering.
- **Science Specialist (SCI)**: Payload investigations, sample extraction, spectrometry, planetary surface science.
- **Flight Engineer (ENG)**: Life support maintenance, power bus cross-ties, thermal loops, robotics operations."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Workload Balancing & Redundancy",
                    SectionType = "procedures",
                    SortOrder = 2,
                    Content = @"### Fatigue Mitigation
NASA human factors guidelines mandate a maximum of 8.0 productive work hours per sol for critical flight tasks. Extended high-stress shifts increase human error rates exponentially. Each primary task must also have a designated cross-trained backup crew member."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "According to human spaceflight operational guidelines, what is the maximum recommended daily workload for high-criticality tasks per sol?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "8.0 hours per sol to avoid cognitive fatigue and operational error",
                        "16.0 hours per sol without rest breaks",
                        "4.0 hours per week only",
                        "Unlimited, provided caffeine rations are doubled"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "NASA flight rules limit critical tasks to approximately 8 hours per sol to prevent fatigue-induced human error."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why is cross-training redundancy required across spacecraft crew members?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To ensure certified backup operators can assume critical duties if a primary crew member becomes incapacitated",
                        "To reduce the number of seats needed on the spacecraft",
                        "To eliminate the need for ground communication with Mission Control",
                        "To allow crew members to rotate pilot duties randomly every hour"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Cross-training ensures critical capabilities (such as manual piloting or medical response) survive crew illness or injury."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "Who holds final operational decision authority for onboard crew safety during an emergency?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "The Spacecraft Commander (CDR)",
                        "The Science Specialist",
                        "The public relations liaison",
                        "The lowest-ranking crew member"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The Commander maintains final onboard authority and accountability for the crew and vehicle."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("60606060-6060-6060-6060-606060606103"),
                    LessonId = lessonId,
                    ExerciseNumber = 3,
                    Title = "LAB 03 – Crew Task Assignment",
                    Scenario = "Review astronaut profiles across Commander, Pilot, Science Specialist, and Flight Engineer. Assign mission responsibilities without exceeding 8 hours/sol workload and assign certified backups.",
                    LearningObjective = "Apply Crew Resource Management (CRM) principles, balance astronaut workload hours, and assign redundant roles.",
                    InitialConditions = "{\"crewCount\": 4, \"unassignedTasks\": 6}",
                    AvailableActions = "[\"ASSIGN_ROLE_TASKS\", \"MONITOR_WORKLOAD\", \"SET_BACKUP_ASTRONAUT\", \"VERIFY_CERTIFICATIONS\"]",
                    EvaluationCriteria = "{\"maxHoursPerCrew\": 8.0, \"allTasksAssigned\": true, \"backupAssigned\": true}",
                    SortOrder = 3
                }
            }
        };
    }

    private static Lesson CreateLesson04()
    {
        var lessonId = Guid.Parse("60606060-6060-6060-6060-606060606004");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module06Id,
            LessonNumber = 4,
            Title = "Communication Protocols",
            Description = "Master standardized space-to-ground communications syntax, three-way read-back verification, CAPCOM coordination loops, and interplanetary signal latency.",
            Content = "Learn the radio etiquette of human spaceflight: brevity codes, call sign conventions, Loss-of-Signal (LOS) / Acquisition-of-Signal (AOS), and managing delays.",
            EstimatedDurationMinutes = 60,
            SortOrder = 4,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Space-to-Ground Radio Protocols",
                    SectionType = "core_concept",
                    SortOrder = 1,
                    Content = @"### Standardized Syntax
Communications in mission control follow strict protocols: 'Caller to Receiver, Message'. Only one designated ground controller—the **Capsule Communicator (CAPCOM)**—speaks directly to the astronauts on the air-to-ground loop to eliminate conflicting instructions."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Three-Way Read-Back & Signal Latency",
                    SectionType = "procedures",
                    SortOrder = 2,
                    Content = @"### Verification & Latency
- **Read-Back Requirement**: For all critical flight commands (valve toggles, burn vectors, hatch isolations), the receiving crew member must read back the exact parameters verbatim.
- **Interplanetary Latency**: Lunar communications experience ~1.3s delay each way; Mars communications face between 3 and 22 minutes one-way, necessitating autonomous packet-based operations."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "What is the primary role of the Capsule Communicator (CAPCOM) in Mission Control?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To act as the sole voice conduit communicating directly with the astronaut crew on air-to-ground voice loops",
                        "To manage the press and media broadcasts exclusively",
                        "To write flight software code during rocket ascent",
                        "To cook meals for the ground flight director"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "CAPCOM is the single voice speaking to the astronauts, consolidating technical input from all ground specialists into clear, concise commands."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "Why is verbatim 'three-way read-back' mandatory for critical spaceflight commands?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To confirm that the command was heard and understood accurately without ambiguity before execution",
                        "To delay execution so ground control can rethink the plan",
                        "To test if the microphone audio levels are loud enough",
                        "To record astronaut voices for promotional videos"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Read-backs verify that numerical vectors, switch positions, and procedure steps were received without error."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "How does light-speed communication latency impact Martian surface operations compared to low Earth orbit?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Mars round-trip delays range from 6 to 44 minutes, preventing real-time joysticking and requiring crew autonomy",
                        "Mars signals travel faster than light due to thinner atmosphere",
                        "No radio communication is possible between Earth and Mars",
                        "Audio signals are converted into optical laser pulses without delay"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The 3 to 22 minute one-way delay makes conversational real-time control impossible, requiring high crew autonomy."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("60606060-6060-6060-6060-606060606104"),
                    LessonId = lessonId,
                    ExerciseNumber = 4,
                    Title = "LAB 04 – Mission Communication Challenge",
                    Scenario = "Operate the CAPCOM voice console, format structured status reports, execute three-way read-back verifications, and manage interplanetary communication delays.",
                    LearningObjective = "Execute standardized radio protocol, enforce read-back verification, and manage Deep Space Network latency.",
                    InitialConditions = "{\"activeChannel\": \"AIR_TO_GROUND_1\", \"pendingPackets\": 3}",
                    AvailableActions = "[\"DISPATCH_FLIGHT_INSTRUCTION\", \"REQUEST_READBACK\", \"ACKNOWLEDGE_SITREP\", \"QUEUE_LATENCY_BUFFER\"]",
                    EvaluationCriteria = "{\"syntaxCorrect\": true, \"readbackVerified\": true, \"commsProtocolCompliance\": 100}",
                    SortOrder = 4
                }
            }
        };
    }

    private static Lesson CreateLesson05()
    {
        var lessonId = Guid.Parse("60606060-6060-6060-6060-606060606005");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module06Id,
            LessonNumber = 5,
            Title = "Resource Allocation",
            Description = "Calculate metabolic consumable requirements (O2, H2O, food), electrical power budgets (kW/sol), propulsion delta-V, and preserve mandatory emergency reserves.",
            Content = "Master the logistics of life support and propulsion: metabolic rates (0.84 kg O2/day, 2.5 L H2O/day), battery cycling, and reserve margin flight rules.",
            EstimatedDurationMinutes = 60,
            SortOrder = 5,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Human Metabolic Consumable Budgets",
                    SectionType = "core_concept",
                    SortOrder = 1,
                    Content = @"### Daily Crew Requirements
A standard astronaut consumes approximately:
- **Oxygen**: 0.84 kg / crew / 24h
- **Drinking & Food Hydration Water**: 2.5 liters / crew / 24h
- **Hygiene & Flush Water**: 1.5 to 2.5 liters / crew / 24h
- **Metabolic Energy**: 2,800 to 3,200 kcal / day
Multiplying these values by crew size and mission duration yields total consumable mass."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Reserve Margin Flight Rules",
                    SectionType = "procedures",
                    SortOrder = 2,
                    Content = @"### Emergency Reserves
Flight rules mandate that planned resource usage must never encroach upon the emergency reserve (typically 20% to 25% of total launch capacity). If consumable consumption forecasts indicate reserve depletion before scheduled re-entry, immediate conservation mode must be declared."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "What is the standard metabolic oxygen consumption rate for an active astronaut in human spaceflight planning?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Approximately 0.84 kg per astronaut per 24-hour day",
                        "Approximately 15.0 kg per astronaut per hour",
                        "0.05 kg per week",
                        "50.0 liters per minute regardless of pressure"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Standard NASA baseline metabolic consumption models budget 0.84 kg of O2 per human per day under nominal workload."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is the primary operational purpose of mandatory consumable emergency reserves (>= 20-25%)?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To provide life-support continuity during trajectory delays, docking wave-offs, or equipment leaks",
                        "To intentionally make the spacecraft heavier for aerodynamic re-entry",
                        "To supply fuel for unapproved joyrides around the Moon",
                        "To eliminate the need for water recycling systems"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Emergency reserves protect the crew in scenarios where docking fails, orbital burns are delayed, or systems suffer minor leaks."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "If electrical battery reserves fall below the minimum threshold during an eclipse phase, what action must the crew take?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Shed non-essential electrical loads (payload heaters, non-critical avionics) to protect life support and GNC buses",
                        "Vent oxygen tanks into the cabin to increase air circulation",
                        "Shut down all life-support computers permanently",
                        "Speed up spacecraft velocity by burning all remaining propellant"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Load-shedding deactivates non-essential experiments and equipment to ensure critical guidance and life support systems remain powered."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("60606060-6060-6060-6060-606060606105"),
                    LessonId = lessonId,
                    ExerciseNumber = 5,
                    Title = "LAB 05 – Mission Resource Allocation",
                    Scenario = "Review resource inventories across oxygen, water, food rations, battery kWh, and delta-V propellant. Allocate daily consumption and preserve a minimum 25% emergency reserve.",
                    LearningObjective = "Calculate consumable usage, budget electrical loads, and maintain mandatory safety reserves.",
                    InitialConditions = "{\"o2TotalKg\": 250, \"waterTotalLiters\": 600, \"batteryTotalKwh\": 120}",
                    AvailableActions = "[\"ALLOCATE_O2_BUDGET\", \"ALLOCATE_WATER_BUDGET\", \"SHED_ELECTRICAL_LOADS\", \"LOCK_EMERGENCY_RESERVE\"]",
                    EvaluationCriteria = "{\"reservePercentMin\": 25, \"capacityExceeded\": false, \"consumptionBalanced\": true}",
                    SortOrder = 5
                }
            }
        };
    }

    private static Lesson CreateLesson06()
    {
        var lessonId = Guid.Parse("60606060-6060-6060-6060-606060606006");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module06Id,
            LessonNumber = 6,
            Title = "Mission Control Coordination",
            Description = "Examine the Mission Control Center (MCC) architecture, specialized console positions, real-time telemetry monitoring, GO/NO-GO polling sequences, and contingency decision-making.",
            Content = "Step onto the Flight Control floor: the roles of FLIGHT, EECOM, GNC, FAO, SURGEON, INCO, executing formal polling calls, and responding to telemetry anomalies.",
            EstimatedDurationMinutes = 60,
            SortOrder = 6,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Mission Control Console Positions",
                    SectionType = "core_concept",
                    SortOrder = 1,
                    Content = @"### Console Team Structure
- **FLIGHT (Flight Director)**: Overall operational leader with executive decision authority.
- **CAPCOM**: Communicates with the astronaut crew.
- **EECOM**: Electrical, Environmental, and Consumables Manager.
- **GNC**: Guidance, Navigation, and Control Officer.
- **FAO (Flight Activities Officer)**: Manages timelines, checklists, and scheduling.
- **SURGEON**: Flight Surgeon monitoring crew biometrics and radiation exposure."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. GO / NO-GO Polling Sequence",
                    SectionType = "procedures",
                    SortOrder = 2,
                    Content = @"### Formal Polling Protocol
Before any major milestone (TLI burn, Lunar Descent, Airlock Depressurization), the Flight Director polls each discipline console sequentially. A single 'NO-GO' from any system specialist immediately pauses the countdown until the anomaly is diagnosed or bypassed."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Which console position in Mission Control monitors the life support systems, cabin atmosphere, and electrical power distribution?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "EECOM (Electrical, Environmental, and Consumables Officer)",
                        "FDO (Flight Dynamics Officer)",
                        "Public Affairs Officer (PAO)",
                        "Ground Logistics Coordinator"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "EECOM is responsible for cabin atmosphere, ECLSS loops, thermal controls, and electrical power buses."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What happens during a formal GO / NO-GO polling sequence if a single console position calls 'NO-GO'?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "The Flight Director halts the countdown or planned maneuver until the issue is resolved or an approved workaround is verified",
                        "The Flight Director ignores the call and proceeds anyway",
                        "The spacecraft automatically aborts to orbit immediately",
                        "The flight computers are rebooted without checking the cause"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Any NO-GO call requires the Flight Director to hold the countdown and evaluate the technical constraint."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What documentation governs the pre-planned decisions made by flight controllers during unexpected in-flight anomalies?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "NASA Flight Rules (pre-negotiated, peer-reviewed procedural boundaries)",
                        "General maritime navigation laws",
                        "Personal opinions of the CAPCOM on duty",
                        "Unvetted online forums"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Flight Rules document established contingency protocols agreed upon before launch to avoid hasty, emotional decisions during crises."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("60606060-6060-6060-6060-606060606106"),
                    LessonId = lessonId,
                    ExerciseNumber = 6,
                    Title = "LAB 06 – Mission Control Operations",
                    Scenario = "Act as Flight Director in an interactive Mission Control Center simulation. Execute GO/NO-GO polling, respond to a simulated cooling loop anomaly, and guide crew through nominal return.",
                    LearningObjective = "Coordinate flight control consoles, execute polling calls, and make authoritative contingency decisions.",
                    InitialConditions = "{\"consoleStatus\": \"POLLING\", \"anomalyPresent\": true}",
                    AvailableActions = "[\"POLL_CONSOLES\", \"ISOLATE_COOLING_LOOP\", \"CROSS_TIE_POWER\", \"ISSUE_CAPCOM_INSTRUCTIONS\"]",
                    EvaluationCriteria = "{\"allConsolesPolled\": true, \"anomalyResolved\": true, \"flightRulesCompliant\": true}",
                    SortOrder = 6
                }
            }
        };
    }

    private static Lesson CreateLesson07()
    {
        var lessonId = Guid.Parse("60606060-6060-6060-6060-606060606007");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module06Id,
            LessonNumber = 7,
            Title = "Risk Identification and Mitigation",
            Description = "Implement spaceflight risk management: evaluate likelihood vs. consequence on a 5x5 matrix, prioritize critical threats, develop redundancy mitigations, and plan contingency aborts.",
            Content = "Master the NASA Continuous Risk Management (CRM) framework: risk statements (Condition-If-Then), probability vs impact ratings, risk registers, and abort triggers.",
            EstimatedDurationMinutes = 60,
            SortOrder = 7,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. The 5x5 Risk Matrix & Severity Scoring",
                    SectionType = "core_concept",
                    SortOrder = 1,
                    Content = @"### Quantitative Threat Analysis
Risks are evaluated by multiplying **Likelihood** (1 = Rare, 5 = Near Certain) by **Consequence** (1 = Negligible, 5 = Catastrophic Loss of Crew/Vehicle).
- **Scores 1–7 (Green)**: Low risk, acceptable with routine monitoring.
- **Scores 8–14 (Yellow)**: Moderate risk, requires procedural safeguards.
- **Scores 15–25 (Red)**: Critical risk, flight approval strictly prohibited without an approved mitigation plan."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Risk Mitigation & Contingency Abort Modes",
                    SectionType = "procedures",
                    SortOrder = 2,
                    Content = @"### Redundancy & Abort Planning
1. **Design Redundancy**: Dual or triple modular redundancy (fail-operational, fail-safe).
2. **Operational Workarounds**: Procedure checklists bypassing damaged hardware.
3. **Contingency Aborts**: Pre-planned abort trajectories (e.g., Free-Return Trajectory for Apollo 13, Launch Escape Tower for launch pad aborts)."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "On a standard 5x5 spaceflight risk matrix, what Risk Score threshold categorizes a hazard as 'Critical' (Red)?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Score of 15 to 25 (e.g. Likelihood 3+ with Catastrophic Consequence 5)",
                        "Score of 2 or less",
                        "Any risk that involves computer software",
                        "Only risks that have already caused an accident"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Risks scoring 15 or higher represent high likelihood and/or severe catastrophic consequences requiring mandatory mitigation."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is a 'Fail-Safe' engineering design standard in human spaceflight?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "A system designed so that if a component fails, the vehicle safely transitions to a state that prevents injury or loss of crew",
                        "A system that is completely impossible to break under any circumstances",
                        "A computer program that automatically reboots every 10 seconds",
                        "A policy where crew members are forbidden from touching buttons"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Fail-safe designs ensure that hardware failures isolate hazards and preserve human life (e.g., valves fail in the safe position)."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "Why was the 'Free-Return Trajectory' critical to the survival of the Apollo 13 crew?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Lunar gravity looped the spacecraft naturally back toward Earth without requiring major service module engine burns",
                        "It allowed the spacecraft to land on the Moon automatically",
                        "It recharged the command module batteries using solar energy",
                        "It eliminated the need for oxygen in the lunar module"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The Free-Return trajectory used lunar gravitational slingshot physics to return the crippled spacecraft home safely."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("60606060-6060-6060-6060-606060606107"),
                    LessonId = lessonId,
                    ExerciseNumber = 7,
                    Title = "LAB 07 – Mission Risk Assessment",
                    Scenario = "Conduct a formal continuous risk assessment on a 5x5 matrix. Identify technical, environmental, and biomedical hazards, formulate mitigation plans for critical items, and define abort triggers.",
                    LearningObjective = "Calculate risk priority scores, formulate redundant mitigations, and plan contingency abort modes.",
                    InitialConditions = "{\"unmitigatedRisks\": 3, \"maxAllowedUnmitigated\": 0}",
                    AvailableActions = "[\"EVALUATE_LIKELIHOOD_CONSEQUENCE\", \"FORMULATE_MITIGATION\", \"SET_ABORT_TRIGGERS\", \"AUDIT_RISK_REGISTER\"]",
                    EvaluationCriteria = "{\"criticalRisksMitigated\": 100, \"abortCriteriaDefined\": true, \"riskMatrixAuditPass\": true}",
                    SortOrder = 7
                }
            }
        };
    }
}
