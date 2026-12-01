using System.Text.Json;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Data;

public static class DbInitializerModule08
{
    public static readonly Guid Module08Id = Guid.Parse("80808080-8080-8080-8080-808080808080");

    public static async Task SeedModule08Async(ApplicationDbContext context, Guid courseId)
    {
        var existingModule = await context.TrainingModules
            .Include(m => m.Lessons)
                .ThenInclude(l => l.Sections)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.QuizQuestions)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.PracticalExercises)
            .FirstOrDefaultAsync(m => m.ModuleNumber == 8 && m.CourseId == courseId);

        if (existingModule == null)
        {
            var module08 = new TrainingModule
            {
                TrainingModuleId = Module08Id,
                CourseId = courseId,
                ModuleNumber = 8,
                Title = "LEADERSHIP & CREW RESOURCE MANAGEMENT",
                Description = "Develop leadership, teamwork, communication, situational awareness, and decision-making skills in simulated space mission environments. Teach students how effective crew coordination and human factors influence mission safety and success.",
                Difficulty = "University Capstone / Professional Skills",
                EstimatedDurationMinutes = 420,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow,
                Lessons = CreateModule08Lessons()
            };

            context.TrainingModules.Add(module08);
            await context.SaveChangesAsync();
        }
        else
        {
            if (existingModule.Lessons.Count < 7)
            {
                var existingLessons = existingModule.Lessons.ToList();
                context.Lessons.RemoveRange(existingLessons);
                await context.SaveChangesAsync();

                var lessons = CreateModule08Lessons();
                foreach (var l in lessons)
                {
                    l.TrainingModuleId = existingModule.TrainingModuleId;
                    context.Lessons.Add(l);
                }
                await context.SaveChangesAsync();
            }
        }
    }

    private static List<Lesson> CreateModule08Lessons()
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
        var lessonId = Guid.Parse("80808080-8080-8080-8080-808080808001");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module08Id,
            LessonNumber = 1,
            Title = "Team Coordination in Human Spaceflight",
            Description = "Crew roles, mutual support, shared mental models, information exchange protocols, closed-loop communications, and workload balancing during high-tempo operations.",
            Content = "Master the art of team synchronization in isolated, confined, and extreme (ICE) environments, preventing single-point human performance failures through mutual support.",
            EstimatedDurationMinutes = 60,
            SortOrder = 1,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Crew Roles & Mutual Support",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### NASA Behavioral Health and Performance Principles
Human space missions are executed not by heroic individuals, but by tightly interdependent teams.
- **Shared Mental Model**: All crew members must share a common, accurate understanding of current mission objectives, equipment status, and procedural timelines.
- **Cross-Monitoring & Mutual Support**: Team members actively observe each other’s tasks to catch inadvertent slips or procedural omissions before they become systemic failures.
- **Back-Up Behavior**: When one crew member experiences high task saturation (e.g., flight engineer managing a power bus anomaly during EVA ingress), fellow crew members proactively take over secondary administrative tasks without being asked."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Closed-Loop Communication & Readback",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Standardized Spaceflight Radio Protocol
Miscommunications in microgravity can be lethal. NASA and international partners mandate **Closed-Loop (Three-Way) Communication**:
1. **Sender Transmits**: Clear, concise message with sender callsign, recipient, and explicit directive (e.g., 'Capcom, Houston: Open Valve 4B-Vent').
2. **Recipient Reads Back**: Verbatim repeat of critical parameters to verify acoustic and conceptual comprehension ('Houston, Capcom: Opening Valve 4B-Vent').
3. **Sender Confirms**: Final validation before valve actuation ('Capcom, Houston: That is correct. Proceed')."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Workload Balancing & Task Saturation",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Avoiding Cognitive Bottlenecks
- **Task Saturation Signs**: Tense voice pitch, tunnel vision, missing radio calls, and skipping checklist steps.
- **Redistribution Strategy**: Re-delegate non-critical housekeeping to off-duty or pilot workstations to protect the primary operator’s cognitive bandwidth."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "In Crew Resource Management (CRM), what does a 'Shared Mental Model' mean?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "All crew members share a common, accurate understanding of mission objectives, system status, and each other's responsibilities",
                        "Astronauts think exactly the same thoughts at all times",
                        "A supercomputer directly transfers memories between astronauts",
                        "Crew members memorize every sentence of the technical manual without looking at checklists"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "A shared mental model ensures all team members have a synchronized understanding of the situation, enabling anticipation of teammates' needs."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is the primary purpose of mandatory Three-Way Closed-Loop Communication in aerospace operations?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To verify beyond doubt that critical instructions are heard, understood, and checked before physical actuation",
                        "To make radio recordings longer for historical archives",
                        "To allow ground computers to translate Russian to English",
                        "To test microphone battery voltage levels"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Three-way communication verifies that instructions were accurately understood, preventing execution of misinterpreted commands."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "When a crew member shows early signs of task saturation (tunnel vision, missing callouts), what should teammates do?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Proactively provide back-up behavior by taking over secondary tasks to reduce their cognitive load",
                        "Criticize them publicly over the open space-to-ground radio loop",
                        "Ignore it and wait for an emergency alarm to ring",
                        "Give them more tasks to test their mental toughness"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Back-up behavior is a core CRM competency where teammates redistribute secondary workload to prevent catastrophic error."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("80808080-8080-8080-8080-808080808101"),
                    LessonId = lessonId,
                    ExerciseNumber = 1,
                    Title = "LAB 01 – Crew Coordination Challenge",
                    Scenario = "Coordinate a multi-step airlock depressurization and solar array repositioning task between four crew members. Allocate roles according to specialization, balance daily workload under 8.5 hours, and enforce closed-loop readback.",
                    LearningObjective = "Distribute operational responsibilities, manage workload balance, and practice closed-loop communication.",
                    InitialConditions = "{\"crewCount\": 4, \"tasksPending\": 4, \"readbackRequired\": true}",
                    AvailableActions = "[\"ASSIGN_ROLE_TASKS\", \"VERIFY_READBACK\", \"AUDIT_WORKLOAD_HOURS\", \"CROSS_CHECK_PROCEDURE\"]",
                    EvaluationCriteria = "{\"allTasksAssigned\": true, \"workloadUnderMax\": true, \"crossChecksVerified\": true}",
                    SortOrder = 1
                }
            }
        };
    }

    private static Lesson CreateLesson02()
    {
        var lessonId = Guid.Parse("80808080-8080-8080-8080-808080808002");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module08Id,
            LessonNumber = 2,
            Title = "Leadership Under Pressure",
            Description = "Mission commander responsibilities, adaptable leadership styles (autocratic vs. consultative), prioritizing tasks during emergencies, delegation, and maintaining team confidence.",
            Content = "Learn how aerospace commanders lead through life-threatening spacecraft anomalies, balancing consultative team input during diagnosis with authoritative command during immediate-action emergency steps.",
            EstimatedDurationMinutes = 60,
            SortOrder = 2,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Adaptable Leadership: Autocratic vs. Consultative",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Situational Leadership Spectrum
An astronaut commander must fluidly transition between leadership modes based on available decision time:
- **Immediate-Action Phase (Seconds)**: Authoritative / Autocratic. E.g., during rapid cabin decompression or fire, the commander immediately gives crisp, non-negotiable directives ('Don oxygen masks. Isolate Node 2 hatch now!'). Deliberation or consensus-building here would be fatal.
- **Diagnostic / Planning Phase (Minutes to Hours)**: Consultative / Collaborative. Once immediate survival is secured, the commander actively solicits input from the flight engineer, pilot, and ground flight director before making irreversible reconfiguration choices."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Prioritizing Under Time Pressure: Aviate, Navigate, Communicate",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### The Aerospace Hierarchy of Survival
1. **Aviate (Maintain Life & Control)**: Keep the spacecraft alive, atmosphere breathable, and attitude stable.
2. **Navigate (Determine Vector)**: Understand where the ship is and where it is heading.
3. **Communicate (Inform Ground & Crew)**: Inform mission control only after life-threatening parameters are contained."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Psychological Safety & Trust",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Encouraging Crew Speak-Up
A commander who punishes dissenting views creates **authority gradient paralysis**, where junior crew members hesitate to point out fatal errors. Effective leaders explicitly welcome safety challenges: 'If you see me doing something incorrect, speak up immediately.'"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "During an immediate life-threatening emergency (e.g., sudden cabin fire or explosive decompression), which leadership style is appropriate for the commander?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Authoritative / Directive command with immediate, non-negotiable survival instructions",
                        "Calling an open committee meeting to vote on options",
                        "Laissez-faire leadership letting each crew member decide what they want to do",
                        "Waiting 30 minutes for an email response from ground control"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "During immediate survival emergencies, authoritative directive leadership is required to execute immediate-action memory items without delay."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is the danger of a steep 'Authority Gradient' aboard a space mission?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Junior crew members may feel intimidated and fail to speak up when they notice an error made by the commander",
                        "The space station will spin faster around Earth",
                        "The life-support fans will consume more electricity",
                        "The spacesuit visors will become foggy"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "A steep authority gradient discourages crew members from speaking up, allowing preventable commander errors to go uncorrected."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "In the classic aerospace rule 'Aviate, Navigate, Communicate', what must a commander ensure is completed first during an in-flight anomaly?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Stabilize life support, attitude, and immediate spacecraft survival before spending time drafting ground messages",
                        "Call public relations to schedule a press interview",
                        "Calculate long-term orbital trajectories for next month",
                        "Write an incident report in a spreadsheet"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Aviate means maintaining immediate physical control and life support before attempting navigation or communication."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("80808080-8080-8080-8080-808080808102"),
                    LessonId = lessonId,
                    ExerciseNumber = 2,
                    Title = "LAB 02 – Leadership Under Pressure",
                    Scenario = "Act as mission commander during an unexpected hydraulic water recovery surge and power bus drop. Weigh conflicting advice from specialist crew, enforce immediate safety prioritization, and issue directives that preserve crew trust.",
                    LearningObjective = "Apply situational leadership, prioritize safety over schedule pressure, and maintain team cohesion.",
                    InitialConditions = "{\"anomaly\": \"ECLSS_WPA_PRESSURE_SURGE\", \"timeLimitSeconds\": 120}",
                    AvailableActions = "[\"CONSULT_SPECIALIST\", \"ISSUE_DIRECTIVE\", \"PAUSE_EVA_TIMELINE\", \"TRANSMIT_GROUND_STATUS\"]",
                    EvaluationCriteria = "{\"prioritizedSafety\": true, \"communicatedRationale\": true, \"maintainedTeamMorale\": true}",
                    SortOrder = 2
                }
            }
        };
    }

    private static Lesson CreateLesson03()
    {
        var lessonId = Guid.Parse("80808080-8080-8080-8080-808080808003");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module08Id,
            LessonNumber = 3,
            Title = "Situational Awareness in Extreme Environments",
            Description = "Endsley's 3-level SA model (Perception, Comprehension, Projection), identifying warning indicators, shared situational awareness, and recovering from cognitive tunneling.",
            Content = "Master the cognitive architecture of situational awareness: scanning instruments, detecting subliminal system drifts, and maintaining an accurate projection of future mission states.",
            EstimatedDurationMinutes = 60,
            SortOrder = 3,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Endsley's Three Levels of Situational Awareness",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### The Cognitive Model of SA
Dr. Mica Endsley defined Situational Awareness in three progressive tiers:
1. **Level 1 – Perception**: Scanning dials, telemetry, cautions, and alarms (e.g., observing that cabin $p\text{CO}_2$ is currently $2.1\text{ mmHg}$).
2. **Level 2 – Comprehension**: Synthesizing raw data into operational meaning (e.g., understanding that $p\text{CO}_2$ is rising at $0.4\text{ mmHg/hr}$ because the desorbing molecular sieve valve is jammed open).
3. **Level 3 – Projection**: Anticipating future states and consequences (e.g., predicting that within 90 minutes, crew will experience hypercapnic headaches and acidosis unless Bed A is manually flipped)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Cognitive Tunneling & Blind Spots",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### The Trap of Fixation
Under high workload or stress, humans tend to fixate on a single isolated symptom (e.g., trying to reboot a frozen camera monitor) while ignoring catastrophic peripheral alarms (e.g., dropping battery bus voltage).
- **Countermeasure**: Deliberate periodic instrument cross-checks and stepping back to take a '30,000-foot view'."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Recovering Lost Situational Awareness",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Regaining Ground
If you feel confused or disoriented:
1. Stop, breathe, and confess loss of SA to the team ('Crew, I have lost the picture on this valve alignment').
2. Step back to primary instruments (Pressure, Oxygen, Power).
3. Request confirmation from mission control."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "According to Endsley's model of Situational Awareness, what represents 'Level 3 SA'?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Projecting future system states and anticipating what will happen next based on current trends",
                        "Simply reading a number off a digital screen",
                        "Telling ground control that everything is fine without looking",
                        "Memorizing historical mission numbers from the 1960s"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Level 3 SA is the highest tier: using comprehension of current telemetry to accurately predict future states and risks."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is 'Cognitive Tunneling' during spacecraft operations?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Fixating exclusively on one minor task or anomaly while completely missing critical changes in other systems",
                        "Walking through the tunnel connecting two space station modules",
                        "Using noise-canceling headphones to listen to music",
                        "Sleeping inside a sleeping bag strapped to the wall"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Cognitive tunneling is attentional narrowing under stress, causing operators to ignore critical peripheral warning cues."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What is the recommended first step when an astronaut realizes they have lost situational awareness during a complex task?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Acknowledge loss of SA to teammates, pause non-critical inputs, and verify fundamental life-support and attitude states",
                        "Press random buttons quickly to see if the issue fixes itself",
                        "Conceal the disorientation so others don't lose confidence",
                        "Blame a fellow crew member over the public radio loop"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Immediately communicating loss of SA and returning to primary flight telemetry prevents compound errors."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("80808080-8080-8080-8080-808080808103"),
                    LessonId = lessonId,
                    ExerciseNumber = 3,
                    Title = "LAB 03 – Situational Awareness Challenge",
                    Scenario = "Monitor full spacecraft telemetry across ECLSS, Electrical, Thermal, and Navigation subsystems. Detect early subtle parameter drifts (rising ppCO2, declining battery bus impedance) before audible alarms sound, and formulate projection assessments.",
                    LearningObjective = "Exercise Level 1, 2, and 3 Situational Awareness, avoiding cognitive tunneling under simulated multi-tasking.",
                    InitialConditions = "{\"subsystems\": 4, \"subtleDriftActive\": true}",
                    AvailableActions = "[\"SCAN_TELEMETRY\", \"FLAG_DRIFT_ANOMALY\", \"SYNTHESIZE_COMPREHENSION\", \"PROJECT_FAILURE_TIMELINE\"]",
                    EvaluationCriteria = "{\"driftDetectedEarly\": true, \"level3ProjectionAccurate\": true}",
                    SortOrder = 3
                }
            }
        };
    }

    private static Lesson CreateLesson04()
    {
        var lessonId = Guid.Parse("80808080-8080-8080-8080-808080808004");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module08Id,
            LessonNumber = 4,
            Title = "Human Factors, Circadian Rhythms & Fatigue",
            Description = "Effects of microgravity on sleep architecture, circadian rhythm disruption (16 sunrises/day), cognitive fatigue vulnerability, work-rest scheduling, and error prevention.",
            Content = "Investigate the biological vulnerabilities of human operators in space: circadian desynchronization, micro-sleeps, sleep fragmentation, and procedural countermeasure scheduling.",
            EstimatedDurationMinutes = 60,
            SortOrder = 4,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Sleep Disruption in Low Earth Orbit",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Circadian Challenges Aboard the ISS
- **16 Sunrises Daily**: A 90-minute orbital period destroys natural terrestrial day/night cues.
- **Sleep Architecture Changes**: Astronauts average only 6.0 to 6.4 hours of sleep per night, losing deep slow-wave sleep and REM phases due to noise, floating sensation, and excitement.
- **Cognitive Penalty**: Chronic sleep restriction degrades reaction times, short-term working memory, and vigilance, mirroring the impairment of alcohol intoxication."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Fatigue-Related Error Patterns",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### The Swiss Cheese Model of Failure
Fatigued crew members exhibit classic failure modes:
1. **Omission Errors**: Skipping checklist steps or missing confirmation readbacks.
2. **Cognitive Slowing**: Needing double the time to perform standard mathematical calculations.
3. **Irritability & Emotional Dysregulation**: Snapping at teammates over minor inconveniences."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Fatigue Countermeasures & Flight Rules",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Operational Defenses
- **Protected 8.5-Hour Sleep Blocks**: Strict prohibition against scheduling non-emergency communications during crew sleep.
- **Dynamic Lighting Schedules**: Solid-state blue-enriched LED lighting in the morning to suppress melatonin, shifting to red-shifted low-lux light before sleep.
- **Mandatory Two-Person Cross-Checking**: Required whenever performing hazardous operations (airlock valves, propellant transfers)."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Why do astronauts in low Earth orbit experience severe circadian rhythm disruption without countermeasures?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "The space station orbits Earth every 90 minutes, exposing crew to 16 sunrises and 16 sunsets every 24 hours",
                        "There is no gravity to pull blood into the feet",
                        "The air inside the station has no nitrogen",
                        "Spacecraft computers emit loud radio frequencies that prevent sleep"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Experiencing 16 sunrises and sunsets every 24 hours completely removes normal terrestrial day/night light cues."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "How does chronic sleep debt (under 6 hours/night) affect operational performance during a space mission?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "It significantly degrades reaction time, working memory, vigilance, and increases the rate of checklist omission errors",
                        "It makes astronauts permanently immune to radiation",
                        "It makes astronauts work three times faster with zero mistakes",
                        "It has no measurable effect on human cognitive function"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Extensive NASA human research proves chronic fatigue impairs working memory, vigilance, and increases error rates."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What is a proven environmental lighting countermeasure used aboard the ISS to regulate circadian rhythms?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Blue-enriched LED lighting during waking hours to suppress melatonin, shifting to dim red-spectrum lighting prior to sleep",
                        "Keeping all lights flashing strobe patterns 24 hours a day",
                        "Painting all cabin walls dark black",
                        "Turning off all lights permanently for the entire expedition"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Blue-enriched light suppresses melatonin to promote alertness during duty, while warm red-shifted light enables natural sleep onset."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("80808080-8080-8080-8080-808080808104"),
                    LessonId = lessonId,
                    ExerciseNumber = 4,
                    Title = "LAB 04 – Crew Fatigue Management",
                    Scenario = "Audit the 7-day schedule of a lunar base crew. Identify members accumulating chronic sleep debt and task overload, reschedule non-critical tasks, enforce 8.5-hour protected sleep periods, and observe fatigue score recovery.",
                    LearningObjective = "Recognize human fatigue vulnerabilities, audit circadian workload, and implement operational rest countermeasures.",
                    InitialConditions = "{\"fatigueIndexHigh\": true, \"overloadedCrewMember\": \"CREW-03-MS\"}",
                    AvailableActions = "[\"AUDIT_SLEEP_BLOCKS\", \"RESCHEDULE_NON_CRITICAL_TASKS\", \"INSPECT_FATIGUE_SCORES\", \"ENFORCE_MANDATORY_REST\"]",
                    EvaluationCriteria = "{\"fatigueScoreReduced\": true, \"missionCoverageMaintained\": true}",
                    SortOrder = 4
                }
            }
        };
    }

    private static Lesson CreateLesson05()
    {
        var lessonId = Guid.Parse("80808080-8080-8080-8080-808080808005");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module08Id,
            LessonNumber = 5,
            Title = "Interpersonal Conflict Resolution in Confinement",
            Description = "Psychology of isolated and confined environments (ICE), sources of friction (personalities, workload, cultural differences), active listening, de-escalation, and collaborative problem-solving.",
            Content = "Explore how astronauts manage interpersonal friction during long-duration confinement, turning destructive interpersonal clashes into constructive problem-solving.",
            EstimatedDurationMinutes = 60,
            SortOrder = 5,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Confinement Stresses & Displacement",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### The Extreme Environment Pressure Cooker
In a habitat module no larger than a school bus, minor annoyances easily amplify:
- **Displacement**: When crew members cannot vent frustration at mission control or external stressors, they often unconsciously project annoyance onto their closest crewmates.
- **Third-Quarter Phenomenon**: In long-duration missions, morale often dips and interpersonal friction peaks past the midpoint when novelty has faded and the end is still far away."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. The Five Conflict Resolution Modes",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Thomas-Kilmann Conflict Mode Instrument
1. **Collaborating (Optimal)**: Integrating both parties' underlying concerns to find a win-win solution ('How can we ensure the core sample stays frozen while also sanitizing the life-support tools?').
2. **Compromising**: Both parties yield part of their position to reach an expedient middle ground.
3. **Accommodating**: Yielding to the other person when harmony is more important than the specific issue.
4. **Competing / Autocratic (High Risk)**: Forcing an outcome through positional authority. Creates simmering resentment.
5. **Avoiding (Dangerous)**: Ignoring conflict in confinement allows bitterness to fester into communication breakdown."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Active Listening & De-Escalation Steps",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Constructive Dialogue Protocol
- **Validate Emotions**: 'I understand that you worked a 10-hour shift and are exhausted.'
- **Focus on the Problem, Not the Personality**: Attack the shared procedural glitch, not the individual.
- **Agree on Concrete Future Norms**: Document who sanitizes which workstation at what hour."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "Why is the 'Avoiding' conflict mode particularly dangerous during long-duration space missions?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "In confined habitats, unresolved friction does not disappear; it festers into emotional withdrawal and dangerous communication breakdown",
                        "Avoiding conflict causes the spacesuit batteries to drain faster",
                        "The space station will fall out of orbit",
                        "Mission control will immediately cancel all future space missions"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "In confined isolated environments, avoiding conflict allows resentment to simmer, eventually destroying crew communication and flight safety."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is the core principle of 'Collaborative' conflict resolution?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Working together to uncover the underlying needs of both crew members and engineering a win-win solution",
                        "Ordering the junior crew member to surrender and obey without speaking",
                        "Flipping a coin to determine who wins the argument",
                        "Asking mission control to fire one of the astronauts immediately"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Collaborative conflict resolution focuses on mutual underlying needs to create a constructive solution that satisfies all parties."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What psychological phenomenon causes astronauts under stress to direct frustration toward their fellow crewmates rather than external stressors?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Displacement",
                        "Coriolis effect",
                        "Hydrostatic pressure",
                        "Photosynthesis"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Displacement is an unconscious defense mechanism where frustration caused by external factors is vented onto colleagues."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("80808080-8080-8080-8080-808080808105"),
                    LessonId = lessonId,
                    ExerciseNumber = 5,
                    Title = "LAB 05 – Crew Conflict Resolution",
                    Scenario = "Intervene in a heated dispute between Flight Engineer Elena and Specialist Marcus over glovebox contamination and rest schedules. Choose dialogue options that validate perspectives, de-escalate tension, and establish collaborative operating norms.",
                    LearningObjective = "Practice active listening, defuse interpersonal tension, and achieve collaborative conflict resolution.",
                    InitialConditions = "{\"conflictActive\": true, \"tensionScore\": 85}",
                    AvailableActions = "[\"VALIDATE_PERSPECTIVES\", \"REFRAME_SHARED_GOAL\", \"RESTRUCTURE_EQUIPMENT_SCHEDULE\", \"EVALUATE_COOPERATION\"]",
                    EvaluationCriteria = "{\"deescalationSuccessful\": true, \"winWinOutcomeAchieved\": true}",
                    SortOrder = 5
                }
            }
        };
    }

    private static Lesson CreateLesson06()
    {
        var lessonId = Guid.Parse("80808080-8080-8080-8080-808080808006");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module08Id,
            LessonNumber = 6,
            Title = "Decision-Making Under Uncertainty",
            Description = "Operational decision trees, Bayesian thinking, risk-reward trade space, managing incomplete data, avoiding confirmation bias, and conservative decision principles.",
            Content = "Master the aerospace methodology for making high-stakes decisions when sensor data is noisy, contradictory, or incomplete, adhering to conservative operational bounds.",
            EstimatedDurationMinutes = 60,
            SortOrder = 6,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Decisions in the Fog of Operations",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Incomplete Information Realities
In actual spaceflight, you will rarely possess 100% certainty:
- **Noisy Telemetry**: An oxygen sensor may oscillate between nominal and warning due to sensor degradation or actual leak.
- **Confirmation Bias**: The dangerous psychological tendency to search only for data that confirms your favored hypothesis while ignoring red flags that disconfirm it.
- **Devil's Advocate Protocol**: In NASA mission management, a designated officer is tasked with arguing against the consensus plan to uncover fatal hidden assumptions."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. The FOR-DEC Decision Framework",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Structured Operational Reasoning
- **Facts (F)**: What is confirmed true? What is uncertain?
- **Options (O)**: What operational branches are viable?
- **Risks (R)**: What are the failure modes and reversibility of each option?
- **Decision (D)**: Choose the conservative course of action.
- **Execution (E)**: Clearly communicate task assignments.
- **Check (C)**: Continuously evaluate if reality matches the predicted outcome."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Conservative Operational Principle",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### NASA Flight Safety Rule
When evaluating two competing courses of action under uncertainty:
- **Rule**: Always select the path that maximizes crew survival margin and maintains future abort options, even if it delays secondary science objectives."
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "When facing an operational decision with incomplete and contradictory telemetry, what is the 'Conservative Decision Principle'?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Choose the course of action that assumes worst-case failure and preserves crew safety and future recovery options",
                        "Assume the best-case scenario and proceed at maximum speed",
                        "Flip a coin and ignore all warning alarms",
                        "Wait until a catastrophic explosion occurs to be 100% certain what was wrong"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The conservative operational principle dictates choosing the safest option that preserves crew survival and abort capabilities."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "How can a mission crew actively protect themselves from 'Confirmation Bias' during troubleshooting?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Designate a team member to act as Devil's Advocate to actively seek evidence that disproves the preferred hypothesis",
                        "Only look at instruments that show green nominal lights",
                        "Agree with the first idea proposed by the loudest person",
                        "Turn off the telemetry monitors"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "A structured Devil's Advocate role challenges consensus assumptions, uncovering hidden risks that confirmation bias would overlook."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "In the FOR-DEC aeronautical decision-making model, what does the final 'C' stand for?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Check: Continuously monitor system telemetry to verify the decision is having the intended effect",
                        "Cancel: Abort the entire space program",
                        "Celebrate: Declare total victory immediately",
                        "Confuse: Send scrambled signals to ground control"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The 'Check' phase ensures the loop is closed by verifying system feedback matches expectations."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("80808080-8080-8080-8080-808080808106"),
                    LessonId = lessonId,
                    ExerciseNumber = 6,
                    Title = "LAB 06 – Critical Decision-Making",
                    Scenario = "Evaluate an anomalous thermal spike and ambiguous pressure drop during a lunar descent burn. Apply the FOR-DEC model under time pressure, resist confirmation bias, and select a conservative course of action.",
                    LearningObjective = "Execute structured decision-making under uncertainty, balancing risk and conservative flight rules.",
                    InitialConditions = "{\"ambiguousTelemetry\": true, \"abortWindowSeconds\": 45}",
                    AvailableActions = "[\"EXECUTE_FOR_DEC\", \"CHALLENGE_ASSUMPTIONS\", \"WEIGH_ABORT_CONSEQUENCES\", \"SELECT_CONSERVATIVE_BRANCH\"]",
                    EvaluationCriteria = "{\"conservativeOptionSelected\": true, \"reasoningDocumented\": true}",
                    SortOrder = 6
                }
            }
        };
    }

    private static Lesson CreateLesson07()
    {
        var lessonId = Guid.Parse("80808080-8080-8080-8080-808080808007");
        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = Module08Id,
            LessonNumber = 7,
            Title = "Mission Debriefing & Continuous Improvement",
            Description = "Anatomy of an operational debrief, just culture vs. blame culture, extracting root causes, documenting lessons learned, and institutionalizing flight improvements.",
            Content = "Learn how high-reliability organizations conduct post-flight debriefs: analyzing events objectively without personal blame to transform errors into organizational resilience.",
            EstimatedDurationMinutes = 60,
            SortOrder = 7,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. The Just Culture Framework",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Blame Culture vs. Learning Culture
- **Blame Culture**: Punishing individuals for honest human errors leads crew to conceal near-misses, guaranteeing that the underlying systemic hazard remains hidden until a catastrophe occurs.
- **Just Culture**: Distinguishes between honest slips/cognitive fatigue and willful recklessness. Honest mistakes are analyzed openly as valuable learning opportunities."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. The 5-Whys Root Cause Analysis",
                    SectionType = "core_concept",
                    SortOrder = 2,
                    Content = @"### Digging Beneath Surface Errors
When a procedural error happens (e.g., an incorrect valve switch was flipped):
1. Why? The operator reached for the wrong switch.
2. Why? The switch label was identical to an adjacent switch.
3. Why? The ergonomic layout lacked tactile differentiation.
4. Why? The procedure was rushed due to a late timeline change.
5. Root Cause: Schedule compression and non-differentiated switch design, not 'operator carelessness'."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Documenting Actionable Lessons Learned",
                    SectionType = "procedures",
                    SortOrder = 3,
                    Content = @"### Transforming Insights into Standard Operating Procedures
A debrief is useless if it terminates in generic complaints. Every finding must generate an **Action Item**:
- What physical checklist or software interlock must change?
- Who owns the implementation?
- How will future crews be trained on this scenario?"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 1,
                    QuestionText = "In high-reliability aerospace safety, what is a 'Just Culture'?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "An atmosphere where open reporting of honest human errors is encouraged and treated as learning opportunities without fear of retribution",
                        "A court of law where astronauts are put on trial after every flight",
                        "A policy of firing any astronaut who makes a single mistake",
                        "Ignoring all mistakes and pretending everything was perfect"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "A Just Culture creates psychological safety to openly report errors and near-misses, enabling systemic hazard correction."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 2,
                    QuestionText = "What is the purpose of conducting a '5-Whys' Root Cause Analysis during a post-mission debrief?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "To drill past surface symptoms and uncover underlying procedural, ergonomic, or organizational causes",
                        "To interrogate crew members until someone admits guilt",
                        "To prolong the debrief meeting so crew can skip exercise",
                        "To memorize 5 random numbers for radio verification"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "The 5-Whys technique methodically drills down to uncover organizational, procedural, or design root causes."
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    SortOrder = 3,
                    QuestionText = "What must every valid finding in an aerospace mission debrief report conclude with?",
                    Options = JsonSerializer.Serialize(new[]
                    {
                        "Concrete, measurable action items with assigned owners to update procedures, software, or training",
                        "A generic apology written by the commander",
                        "A celebratory dinner",
                        "A warning not to talk about the flight in public"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "A debrief produces value only when lessons learned are codified into concrete operational action items."
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = Guid.Parse("80808080-8080-8080-8080-808080808107"),
                    LessonId = lessonId,
                    ExerciseNumber = 7,
                    Title = "LAB 07 – Mission Debriefing Challenge",
                    Scenario = "Conduct a full post-flight debriefing of the lunar research expedition. Analyze team coordination metrics, review procedural timeline slips, perform a 5-Whys root cause analysis of the water recovery surge, and submit an authoritative Lessons Learned report.",
                    LearningObjective = "Execute an objective, blame-free mission debrief and generate actionable lessons learned.",
                    InitialConditions = "{\"expeditionCompleted\": true, \"recordedEvents\": 14}",
                    AvailableActions = "[\"REVIEW_TIMELINE_LOGS\", \"EXECUTE_5_WHYS_ANALYSIS\", \"IDENTIFY_SYSTEMIC_FACTORS\", \"GENERATE_ACTION_ITEMS\"]",
                    EvaluationCriteria = "{\"rootCausesIdentified\": true, \"actionItemsFormulated\": true}",
                    SortOrder = 7
                }
            }
        };
    }
}
