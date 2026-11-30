using System.Text.Json;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Check if course already exists
        var existingCourse = await context.Courses
            .Include(c => c.TrainingModules)
                .ThenInclude(m => m.Lessons)
                    .ThenInclude(l => l.Sections)
            .Include(c => c.TrainingModules)
                .ThenInclude(m => m.Lessons)
                    .ThenInclude(l => l.QuizQuestions)
            .FirstOrDefaultAsync(c => c.Title == "Astronaut Fundamentals");

        // Ensure Course exists
        Course course = existingCourse ?? new Course
        {
            CourseId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Title = "Astronaut Fundamentals",
            Description = "Comprehensive university-level foundation program preparing the next generation of engineers, scientists, and mission commanders for human spaceflight operations.",
            Category = "FOUNDATION",
            Difficulty = "Beginner / University Foundation",
            EstimatedDurationMinutes = 180,
            IsPublished = true,
            CreatedAt = DateTime.UtcNow
        };

        if (existingCourse == null)
        {
            context.Courses.Add(course);
            await context.SaveChangesAsync();
        }

        // Seed Module 01 if needed
        var trainingModule = course.TrainingModules?.FirstOrDefault(m => m.ModuleNumber == 1)
            ?? await context.TrainingModules.FirstOrDefaultAsync(m => m.ModuleNumber == 1 && m.CourseId == course.CourseId);

        if (trainingModule == null)
        {
            trainingModule = new TrainingModule
            {
                TrainingModuleId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                CourseId = course.CourseId,
                ModuleNumber = 1,
                Title = "ASTRONAUT FUNDAMENTALS",
                Description = "Discover the science, technology, responsibilities, and operations behind human spaceflight.",
                Difficulty = "Beginner / University Foundation",
                EstimatedDurationMinutes = 180,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow
            };
            context.TrainingModules.Add(trainingModule);
            await context.SaveChangesAsync();
        }

        var existingLessons = await context.Lessons
            .Where(l => l.TrainingModuleId == trainingModule.TrainingModuleId)
            .ToListAsync();

        if (existingLessons.Count < 6)
        {
            if (existingLessons.Any())
            {
                context.Lessons.RemoveRange(existingLessons);
                await context.SaveChangesAsync();
            }

            var lessons = CreateLessons(trainingModule.TrainingModuleId);
            context.Lessons.AddRange(lessons);
            await context.SaveChangesAsync();
        }

        // Seed Module 02: Life Support & Space Habitat Systems
        await DbInitializerModule02.SeedModule02Async(context, course.CourseId);

        // Seed Module 03: EVA & Astronaut Operations
        await DbInitializerModule03.SeedModule03Async(context, course.CourseId);

        // Seed Module 04: Emergency Response & Safety
        await DbInitializerModule04.SeedModule04Async(context, course.CourseId);

        // Seed Module 05: Planetary Science & Exploration
        await DbInitializerModule05.SeedModule05Async(context, course.CourseId);

        // Seed Module 06: Mission Planning & Operations
        await DbInitializerModule06.SeedModule06Async(context, course.CourseId);

        // Seed Module 07: Space Science & Research
        await DbInitializerModule07.SeedModule07Async(context, course.CourseId);

        // Seed Module 08: Leadership & Crew Resource Management
        await DbInitializerModule08.SeedModule08Async(context, course.CourseId);
    }

    private static List<Lesson> CreateLessons(Guid moduleId)
    {
        return new List<Lesson>
        {
            CreateLesson01(moduleId),
            CreateLesson02(moduleId),
            CreateLesson03(moduleId),
            CreateLesson04(moduleId),
            CreateLesson05(moduleId),
            CreateLesson06(moduleId)
        };
    }

    private static Lesson CreateLesson01(Guid moduleId)
    {
        var lessonId = Guid.Parse("33333333-3333-3333-3333-333333333301");
        var lesson = new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 1,
            Title = "History and Evolution of Human Spaceflight",
            Description = "Trace humanity's expansion into orbit, from early rocket pioneers to Apollo lunar landings, the Space Shuttle era, ISS international cooperation, and commercial deep-space architectures.",
            Content = "This foundational lesson examines the technological milestones and political catalysts that propelled human beings into low Earth orbit and beyond.",
            EstimatedDurationMinutes = 30,
            SortOrder = 1,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Introduction & Learning Objectives",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Overview
Human spaceflight represents one of the most technologically demanding achievements in civilization. This lesson analyzes the pivotal programmatic transitions that transformed high-altitude rocketry into sustained interplanetary architecture.

#### Key Learning Objectives:
- Identify key milestones and technological breakthroughs from Vostok 1 and Project Mercury through the Apollo program.
- Contrast the expendable architecture of early spaceflight with the reusable Space Transportation System (Space Shuttle).
- Analyze the geopolitical and engineering significance of the International Space Station (ISS) partnership.
- Assess modern commercial crew programs (NASA Commercial Crew Program, SpaceX Dragon, Boeing Starliner) and the Artemis lunar exploration architecture."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. The Dawn of the Space Age: Vostok & Project Mercury",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Early Ballistic and Orbital Spaceflight
On April 12, 1961, Soviet cosmonaut Yuri Gagarin completed a single 108-minute orbit aboard **Vostok 1**, reaching an apogee of 327 km. The spherical descent module relied on ballistic re-entry, subjecting the pilot to over 8 g deceleration before an automated ejection at 7,000 meters altitude.

In response, the United States accelerated **Project Mercury**. Alan Shepard's suborbital flight on May 5, 1961 (*Freedom 7*) was followed by John Glenn's historic three-orbit orbital flight on February 20, 1962 (*Friendship 7*), launched atop an Atlas LV-3B intercontinental ballistic missile derivative.

> **Key Technical Milestone:**
> Project Mercury demonstrated human pilot capability in microgravity, validated automated three-axis reaction control systems (RCS), and pioneered ablative heat shield thermal protection using phenolic nylon resins."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Apollo & Lunar Exploration Architecture",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### The Apollo Program & Lunar Orbit Rendezvous (LOR)
Between 1968 and 1972, nine Apollo missions ventured to the Moon, with six successful surface landings (Apollo 11 through Apollo 17). 

#### Engineering Innovations of Apollo:
1. **The Saturn V Launch Vehicle:** Stood 110.6 m tall, generating 34.5 MN (7.6 million lbf) of thrust at sea level using five Rocketdyne F-1 engines on the S-IC first stage.
2. **Lunar Orbit Rendezvous (LOR):** Conceived by aerospace engineer John Houbolt, LOR decoupled the Lunar Module (LM) from the Command/Service Module (CSM), dramatically reducing the translunar injection (TLI) mass payload requirement.
3. **Primary Guidance, Navigation, and Control System (PGNCS):** The Apollo Guidance Computer (AGC), developed by MIT Instrumentation Laboratory, introduced real-time pre-emptive multitasking and silicon integrated circuits to autonomous navigation.

On July 20, 1969, Apollo 11's LM *Eagle* touched down in the Sea of Tranquility, fulfilling the objective set forth by President John F. Kennedy."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Reusability, the ISS Era, and Commercial Frontiers",
                    SectionType = "theory",
                    SortOrder = 4,
                    Content = @"### From Space Shuttle to Permanent Microgravity Research
Operating from 1981 to 2011, NASA's **Space Shuttle fleet** (Columbia, Challenger, Discovery, Atlantis, Endeavour) executed 135 missions. It delivered massive payloads into orbit, deployed the Hubble Space Telescope, and assembled the backbone of the International Space Station.

#### The International Space Station (ISS)
Initiated with the launch of the Zarya control module in 1998, the ISS has maintained continuous human presence since Expedition 1 in November 2000. It serves as an orbiting microgravity laboratory operated by NASA, Roscosmos, ESA, JAXA, and CSA.

#### The Modern Commercial & Artemis Era
Under NASA's **Commercial Crew Program**, commercial providers now service low Earth orbit (LEO):
- **SpaceX Crew Dragon:** Autonomous orbital transport using the Falcon 9 reusable booster.
- **Boeing CST-100 Starliner:** Capsule design for multi-mission crew rotation.
- **Artemis Program:** Utilizing the Space Launch System (SLS) super heavy-lift rocket and the Orion spacecraft to establish a permanent human lunar presence at the lunar South Pole and construct the Lunar Gateway orbital station."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **Apogee / Perigee:** The farthest and closest orbital points relative to Earth's center of mass.
- **TLI (Translunar Injection):** The propulsive maneuver that places a spacecraft onto a trajectory toward the Moon.
- **Ablative Thermal Protection:** A heat shield mechanism where material evaporates and carries away extreme aerodynamic heating during atmospheric re-entry.
- **LOR (Lunar Orbit Rendezvous):** Mission architecture where only a specialized landing craft descends to the surface, rendezvousing with a mother ship in lunar orbit.

### Scientific Citations & References
- NASA History Division: *Chariots for Apollo: A History of Manned Lunar Spacecraft* ([NASA SP-4205](https://history.nasa.gov/SP-4205/cover.html))
- NASA Human Spaceflight Archives: *International Space Station Chronology* ([NASA ISS Program](https://www.nasa.gov/international-space-station/))
- NASA Artemis Overview: *Artemis Plan: NASA's Lunar Exploration Program Overview* ([NASA Artemis](https://www.nasa.gov/artemis-program/))"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Who was the first human being to enter space and complete an orbital flight around Earth?",
                    Options = JsonSerializer.Serialize(new[] { "Alan Shepard", "Yuri Gagarin", "John Glenn", "Neil Armstrong" }),
                    CorrectAnswer = 1,
                    Explanation = "Soviet cosmonaut Yuri Gagarin completed a single orbit around Earth aboard Vostok 1 on April 12, 1961.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why was Lunar Orbit Rendezvous (LOR) chosen over Direct Ascent for the Apollo program?",
                    Options = JsonSerializer.Serialize(new[] {
                        "It eliminated the need for a lunar landing craft.",
                        "It significantly reduced the total spacecraft mass that had to be injected toward the Moon.",
                        "It prevented the need for complex docking maneuvers in orbit.",
                        "It used less electrical power during translunar coast."
                    }),
                    CorrectAnswer = 1,
                    Explanation = "LOR allowed a lightweight specialized landing module (LM) to descend to the surface while leaving the heavier Command/Service Module in lunar orbit, dramatically reducing propellant requirements.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Which space station has maintained continuous human presence in low Earth orbit since November 2000?",
                    Options = JsonSerializer.Serialize(new[] { "Mir", "Skylab", "Tiangong", "International Space Station (ISS)" }),
                    CorrectAnswer = 3,
                    Explanation = "The International Space Station (ISS) has had an unbroken human presence since Expedition 1 docked in November 2000.",
                    SortOrder = 3
                }
            }
        };
        return lesson;
    }

    private static Lesson CreateLesson02(Guid moduleId)
    {
        var lessonId = Guid.Parse("33333333-3333-3333-3333-333333333302");
        var lesson = new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 2,
            Title = "Astronaut Roles and Responsibilities",
            Description = "Examine the specialized flight crew positions aboard spacecraft, mission command structures, cross-training disciplines, and team coordination protocols.",
            Content = "Explore the hierarchical and functional division of labor aboard human spacecraft, from the Commander's decision authority to specialized science and EVA duties.",
            EstimatedDurationMinutes = 30,
            SortOrder = 2,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Introduction & Learning Objectives",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Mission Crew Structure
Successful space missions require flawless execution under high operational risk. Crew assignments are divided into specialized technical disciplines designed to ensure redundancy, safety, and mission objective achievement.

#### Learning Objectives:
- Differentiate between the primary crew assignments: Commander, Pilot, Mission Specialist, Flight Engineer, and Science Officer.
- Analyze the command hierarchy and operational decision-making matrix during nominal and off-nominal conditions.
- Understand the rigorous multi-year astronaut candidate (ASCAN) training syllabus and simulation regimens."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Core Flight Crew Positions",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Crew Specialties & Responsibilities

#### 1. Spacecraft Commander (CDR)
Holds ultimate executive authority for vehicle safety, mission execution, and crew well-being. During dynamic flight phases (launch, rendezvous, docking, entry), the Commander monitors flight paths, confirms automated sequencing, and commands abort trajectories if flight parameters breach safety thresholds.

#### 2. Pilot (PLT)
Assists the Commander in controlling and operating the vehicle. The Pilot manages vehicle attitude, thrust vector control, power management, communications telemetry, and manual flight override systems.

#### 3. Mission Specialist (MS) / Flight Engineer (FE)
Specialists trained in orbital habitat systems, extravehicular activity (EVA), robotics operation (e.g., Canadarm2), payload activation, and spacecraft troubleshooting. Aboard the ISS, the Flight Engineer oversees environmental life support, propulsion reboosts, and thermal loops.

#### 4. Science Officer / Payload Specialist
A subject matter expert (physicist, biologist, physician, geologist) dedicated to conducting peer-reviewed microgravity experiments, human physiological investigations, and planetary surface sampling."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Crew Resource Management (CRM) & High-Stress Operations",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Non-Technical Skills & Team Dynamics
Human errors in aerospace operations are rarely caused by isolated technical ignorance; they typically stem from communication breakdowns, situational awareness loss, or task saturation.

#### Tenets of Astronaut CRM:
- **Situational Awareness (SA):** Maintaining real-time cognitive alignment between vehicle state, environmental threats, and mission timelines.
- **Inquiry and Advocacy:** Constructive challenge culture where any crew member, regardless of seniority, is mandated to vocalize anomalies or deviations from flight rules.
- **Workload Management:** Dynamic re-allocation of cognitive tasks during high-stress flight emergencies (e.g., cabin depressurization or toxic ammonia leaks).
- **Cross-Disciplinary Redundancy:** Every crew member is cross-trained in secondary duties (e.g., every commander is certified in basic medical trauma protocols and EVA airlock cycling)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Astronaut Training Lifecycle (ASCAN)",
                    SectionType = "theory",
                    SortOrder = 4,
                    Content = @"### Two Years of Candidate Preparation
Selected candidates undergo rigorous training at NASA's Johnson Space Center (JSC) and partner facilities:
1. **Neutral Buoyancy Laboratory (NBL):** A 6.2-million-gallon pool housing full-scale mockups of ISS modules for simulating EVA spacewalks.
2. **T-38 Talon Jet Operations:** High-speed tactical aviation training designed to build rapid decision-making skills at Mach 1+.
3. **Extreme Environment Analogues:** Wilderness survival in sub-zero winter and desert climates, ESA CAVES subterranean expeditions, and NASA NEEMO underwater habitat missions.
4. **Russian & Partner Language Fluency:** Operational command of Russian and partner terminology for international space station interoperability."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **ASCAN (Astronaut Candidate):** A newly selected trainee undergoing the foundational two-year certification curriculum.
- **Flight Rules:** The predetermined repository of documented operational procedures governing actions in response to vehicle contingencies.
- **NBL (Neutral Buoyancy Laboratory):** The specialized aquatic facility used to simulate the weightless dynamics of EVAs.
- **Cross-Training:** Systematic instruction across multiple disciplines ensuring crew operational survivability if primary specialists are incapacitated.

### Scientific Citations & References
- NASA Astronaut Selection and Training Office: *Astronaut Candidate Program* ([NASA Astronauts](https://www.nasa.gov/humans-in-space/astronauts/))
- NASA Johnson Space Center: *Flight Crew Operations Directorate Standards* ([NASA JSC](https://www.nasa.gov/johnson/))"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Which crew member holds ultimate executive operational authority for vehicle safety and mission execution?",
                    Options = JsonSerializer.Serialize(new[] { "Mission Specialist", "Science Officer", "Spacecraft Commander", "Flight Director on Earth" }),
                    CorrectAnswer = 2,
                    Explanation = "The Spacecraft Commander has ultimate command authority onboard for vehicle safety, mission execution, and crew well-being.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What is the primary function of NASA's Neutral Buoyancy Laboratory (NBL)?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Simulating hypersonic re-entry heat profiles",
                        "Practicing spacewalk (EVA) procedures using full-scale submerged module mockups",
                        "Testing rocket engine ignition underwater",
                        "Storing cryogenic propellants prior to launch"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The NBL is a 6.2-million-gallon pool where astronauts train in pressurized suits on submerged full-scale modules to simulate microgravity spacewalks.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "In Crew Resource Management (CRM), what does the 'Inquiry and Advocacy' principle dictate?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Only the highest-ranking officer can challenge flight decisions.",
                        "Crew members should defer all technical decisions to automated flight software.",
                        "Any crew member is expected and obligated to vocalize anomalies or deviations from safety protocols.",
                        "Communication should be restricted to Morse code during dynamic maneuvers."
                    }),
                    CorrectAnswer = 2,
                    Explanation = "Inquiry and advocacy requires all crew members, regardless of rank, to assertively raise concerns or discrepancies to preserve flight safety.",
                    SortOrder = 3
                }
            }
        };
        return lesson;
    }

    private static Lesson CreateLesson03(Guid moduleId)
    {
        var lessonId = Guid.Parse("33333333-3333-3333-3333-333333333303");
        var lesson = new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 3,
            Title = "Spacecraft and Spacesuit Systems",
            Description = "Analyze the engineering subsystems that maintain life in the vacuum of space, including structural pressure vessels, life support loops, thermal blankets, and EVA spacesuits.",
            Content = "Explore the integrated avionics, environmental control, propulsion, and personal protective equipment that insulate astronauts from the lethal vacuum of space.",
            EstimatedDurationMinutes = 30,
            SortOrder = 3,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Introduction & Learning Objectives",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### Engineering the Life-Sustaining Envelope
Space is an unforgiving vacuum characterized by intense solar radiation, micrometeoroid debris, and thermal fluctuations between +120°C and -150°C. Spacecraft and spacesuits are miniature habitable ecosystems designed to maintain atmospheric homeostasis.

#### Learning Objectives:
- Identify the architectural division between Crew Modules (CM) and Service Modules (SM).
- Explain the operational mechanics of Environmental Control and Life Support Systems (ECLSS).
- Analyze the multi-layer construction of Extravehicular Mobility Units (EMU/xEMU).
- Detail primary life support backpack (PLSS) thermal and oxygen regulation."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Spacecraft Architecture: Crew & Service Modules",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Anatomy of Human Spacecraft

#### The Crew Module (CM)
The pressurized vessel housing the astronaut crew, display consoles, life support distribution, and re-entry heat shields. Constructed from aluminum-lithium alloy or carbon-composite honeycomb pressure vessels:
- **Atmospheric Pressure:** Maintained at sea-level equivalent (101.3 kPa, 21% O2, 78% N2) on modern vehicles like Crew Dragon and Orion.
- **Avionics & Flight Software:** Triple-redundant fly-by-wire flight control computers.
- **Ablative Base Heat Shield:** Phenolic-impregnated carbon ablator (PICA-X) designed to withstand 2,800°C re-entry temperatures.

#### The Service Module (SM)
The unpressurized mechanical core attached below the crew capsule:
- **Propulsion:** Service propulsion engines and reaction control hypergolic thrusters (MMH/NTO).
- **Power Generation:** High-efficiency Gallium Arsenide solar array wings or cryogenic hydrogen-oxygen fuel cells.
- **Thermal Radiators:** Ammonia or freon thermal loops transferring metabolic and avionics heat to radiating panels."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Environmental Control & Life Support (ECLSS)",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Closed-Loop Life Support
Long-duration spaceflight requires regenerative reclamation systems to minimize resupply mass:
1. **Oxygen Generation Assembly (OGA):** Uses water electrolysis ($2H_2O \rightarrow 2H_2 + O_2$) to generate breathable oxygen.
2. **Carbon Dioxide Removal:** Employs regenerable amine systems or Lithium Hydroxide (LiOH) canisters to prevent hypercapnia:
   $$2LiOH + CO_2 \rightarrow Li_2CO_3 + H_2O$$
3. **Urine Processing & Water Recovery:** Vacuum distillation systems reclaim over 98% of crew urine and humidity condensation, purifying it to drinking standards cleaner than municipal water on Earth."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Extravehicular Mobility Unit (Spacesuit) Systems",
                    SectionType = "theory",
                    SortOrder = 4,
                    Content = @"### The Spacesuit as a One-Person Spacecraft
The NASA Extravehicular Mobility Unit (EMU) and upcoming Exploration EMU (xEMU) provide hours of autonomous life support outside the vehicle:
- **Primary Life Support System (PLSS):** Backpack containing $100\%$ pure oxygen at 29.6 kPa (4.3 psi) to allow flexibility, lithium hydroxide canisters, and sublimation cooling tanks.
- **Liquid Cooling and Ventilation Garment (LCVG):** A skin-tight undergarment woven with over 90 meters of fine tubing circulating chilled water to absorb metabolic heat.
- **Thermal Micrometeoroid Garment (TMG):** Up to 14 alternating layers of Ortho-Fabric (Gore-Tex/Nomex/Kevlar), aluminized Mylar, and Dacron protecting against high-velocity space debris and extreme temperatures.
- **Gold-Coated Visor:** Reflects 90% of intense solar UV and infrared radiation while preserving optical clarity."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **ECLSS:** Environmental Control and Life Support System.
- **PLSS:** Primary Life Support System (the backpack subsystem powering the spacesuit).
- **LCVG:** Liquid Cooling and Ventilation Garment.
- **Hypercapnia:** Toxic accumulation of carbon dioxide ($CO_2$) in the bloodstream resulting from scrubber failure.

### Scientific Citations & References
- NASA Marshall Space Flight Center: *Environmental Control and Life Support System (ECLSS)* ([NASA ECLSS](https://www.nasa.gov/centers-and-facilities/marshall/))
- NASA Johnson Space Center: *Spacesuit Knowledge Base: Evolution of the EMU* ([NASA Spacesuits](https://www.nasa.gov/humans-in-space/spacesuits/))"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What dangerous condition occurs if the spacecraft carbon dioxide removal system (such as LiOH canisters) fails?",
                    Options = JsonSerializer.Serialize(new[] { "Decompression sickness", "Hypercapnia", "Hypothermia", "Radiation sickness" }),
                    CorrectAnswer = 1,
                    Explanation = "Failure of carbon dioxide scrubbers causes carbon dioxide to build up in the atmosphere, leading to hypercapnia (CO2 poisoning), headaches, and asphyxiation.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "How does the Liquid Cooling and Ventilation Garment (LCVG) remove metabolic heat from an astronaut during an EVA?",
                    Options = JsonSerializer.Serialize(new[] {
                        "By circulating chilled gas through the helmet",
                        "By pumping chilled water through 90+ meters of tubing woven adjacent to the skin",
                        "By venting internal oxygen into the vacuum of space",
                        "By using chemical ice packs placed in the boots"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The LCVG uses a network of flexible plastic tubing circulating chilled water close to the astronaut's skin to conduct metabolic heat away to the PLSS sublimator.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why is the outer visor of an EVA spacesuit coated with a thin layer of gold?",
                    Options = JsonSerializer.Serialize(new[] {
                        "To protect against micrometeoroid penetration",
                        "To reflect hazardous solar ultraviolet and infrared radiation",
                        "To provide night-vision amplification",
                        "To prevent the faceplate from fogging up"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "A thin gold layer reflects harmful solar ultraviolet and infrared rays while allowing visible light through, protecting the astronaut's eyes.",
                    SortOrder = 3
                }
            }
        };
        return lesson;
    }

    private static Lesson CreateLesson04(Guid moduleId)
    {
        var lessonId = Guid.Parse("33333333-3333-3333-3333-333333333304");
        var lesson = new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 4,
            Title = "Microgravity and Human Adaptation",
            Description = "Investigate the physics of orbital free fall, physiological adaptations of the human body in weightlessness, musculoskeletal deconditioning, and countermeasure protocols.",
            Content = "Demystify microgravity physics and explore how prolonged orbital residence alters human physiology, from fluid redistribution to neurovestibular sensory rewiring.",
            EstimatedDurationMinutes = 30,
            SortOrder = 4,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Introduction & Learning Objectives",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### The Reality of Microgravity
A common misconception is that gravity does not exist in space. In Low Earth Orbit (approx. 400 km altitude), Earth's gravitational pull is still approximately **$89\%$ to $90\%$ of sea-level gravity**. Spacecraft and astronauts do not float because gravity has vanished; they float because they are in continuous, sustained free fall around the curvature of the Earth.

#### Learning Objectives:
- Distinguish between microgravity (free fall) and hypothetical 'zero gravity'.
- Explain cardiovascular cephalic fluid shifts and neurovestibular Space Motion Sickness (SMS).
- Analyze bone mineral density (BMD) loss and skeletal muscle atrophy mechanisms.
- Evaluate physical exercise regimens (ARED, T2, CEVIS) as countermeasure protocols."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. The Physics of Orbital Free Fall",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Newton's Orbital Cannon Concept
Gravity accelerates orbiting bodies downward at $g = \frac{G M}{r^2}$. However, an orbital velocity of approximately **$7.66\text{ km/s}$ ($27,600\text{ km/h}$)** ensures that as the vehicle falls toward Earth, the planet's spherical surface curves away at the exact same rate.

Because the spacecraft and its occupants are accelerating downward under gravity at identical rates, the normal contact force between astronaut and floor drops to zero ($N = 0$). This state of apparent weightlessness is designated **microgravity** ($10^{-6}\text{ g}$).

```
Trajectory:
      Spacecraft Velocity Vector  -----> (7.7 km/s)
                  \
                   \  Falling due to Gravity (9.8 m/s²)
                    v
            Curvature of the Earth (matches descent rate)
```"
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Human Physiological Adaptations",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Systematic Bodily Changes in Microgravity

#### 1. Cephalic Fluid Shift ('Puffy Face, Bird Legs')
On Earth, gravity pulls approximately 2 liters of blood and interstitial fluids toward the lower extremities. In microgravity, hydrostatic pressure gradients vanish, shifting fluids toward the chest and head. This triggers baroreceptors to perceive an apparent fluid excess, initiating diuresis and reducing overall blood plasma volume by 15-20%.

#### 2. Neurovestibular Discordance & Space Motion Sickness
The otolith organs in the inner ear (which detect linear acceleration and gravity vectors) conflict with visual cues, producing disorientation, nausea, and motion sickness in 60-70% of astronauts during their first 48-72 hours.

#### 3. Spaceflight-Associated Neuro-ocular Syndrome (SANS)
Cephalad fluid shifts increase intracranial pressure, causing flattening of the posterior globe, optic disc edema, and refractive hyperopic vision shifts.

#### 4. Musculoskeletal Deconditioning
Without the mechanical loading of 1 g, osteoclasts resorb bone tissue at an alarming rate of **1.0% to 1.5% of bone mineral density per month** in load-bearing bones (lumbar vertebrae, femur, calcaneus), releasing excess calcium into the bloodstream and raising the risk of kidney stones."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Countermeasure Protocols & Exercise Hardware",
                    SectionType = "theory",
                    SortOrder = 4,
                    Content = @"### Mitigating Deconditioning in Orbit
Astronauts aboard the ISS dedicate 2 to 2.5 hours every day to rigorous exercise using specialized hardware:
- **Advanced Resistive Exercise Device (ARED):** Utilizes vacuum cylinders to simulate free-weight resistance training up to 2,670 N (600 lbf), loading the skeletal structure with deadlifts, squats, and presses.
- **T2 Treadmill (COLBERT):** Employs bungee harnesses pulling the runner down onto the belt with up to 100% body weight equivalent to preserve cardiovascular endurance.
- **Cycle Ergometer with Vibration Isolation and Stabilization (CEVIS):** Provides stationary cycling workouts isolated from the spacecraft hull to avoid vibrating microgravity experiments.
- **Nutritional Countermeasures:** Daily vitamin D supplementation, sodium regulation, and bisphosphonates to inhibit osteoclast bone resorption."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **Free Fall:** The physical motion of an object subjected exclusively to the gravitational force vector.
- **ARED:** Advanced Resistive Exercise Device.
- **SANS:** Spaceflight-Associated Neuro-ocular Syndrome.
- **Osteoclast / Osteoblast:** Cells that break down (resorb) and synthesize bone matrix respectively.

### Scientific Citations & References
- NASA Human Research Program: *Human Body in Space Evidence Reports* ([NASA HRP](https://www.nasa.gov/hrp/))
- National Academies of Sciences: *Review of NASA's Human Research Program Evidence on Bone Loss and Muscle Atrophy* (National Academies Press)"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why do astronauts float inside the International Space Station at 400 km altitude?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Because Earth's gravity does not reach low Earth orbit",
                        "Because the spacecraft and crew are in continuous free fall toward Earth at the same rate that Earth's surface curves away",
                        "Because the station's magnetic coils counteract gravity",
                        "Because air pressure inside the module pushes upwards"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Earth's gravity at ISS altitude is still ~90% of sea-level gravity. Astronauts float because the station and its occupants are in continuous free fall around Earth.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Approximately how much bone mineral density do astronauts lose per month in load-bearing bones without countermeasures?",
                    Options = JsonSerializer.Serialize(new[] { "0.01%", "0.1%", "1.0% to 1.5%", "10% to 15%" }),
                    CorrectAnswer = 2,
                    Explanation = "Without mechanical loading in microgravity, osteoclasts break down bone tissue causing a loss of about 1.0% to 1.5% of bone mineral density per month in load-bearing bones.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What is the primary function of the Advanced Resistive Exercise Device (ARED) on the ISS?",
                    Options = JsonSerializer.Serialize(new[] {
                        "To clean space suit helmets",
                        "To provide vacuum-simulated heavy resistance training to maintain bone and muscle mass",
                        "To spin astronauts in a centrifuge to simulate 1 g",
                        "To monitor brain wave activity during sleep"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "ARED uses vacuum cylinders to apply up to 600 lbf of simulated weight resistance, allowing squats, deadlifts, and presses to combat bone and muscle deconditioning.",
                    SortOrder = 3
                }
            }
        };
        return lesson;
    }

    private static Lesson CreateLesson05(Guid moduleId)
    {
        var lessonId = Guid.Parse("33333333-3333-3333-3333-333333333305");
        var lesson = new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 5,
            Title = "Spaceflight Phases: Launch, Orbit and Landing",
            Description = "Break down the critical flight dynamics phases of an orbital mission: countdown timeline, Max-Q atmospheric ascent, orbital staging, stationkeeping, deorbit burn, and atmospheric re-entry.",
            Content = "Track a complete mission flight profile from the launchpad pad clear through high-dynamic-pressure ascent, circularization, orbital operations, hypersonic re-entry, and landing recovery.",
            EstimatedDurationMinutes = 30,
            SortOrder = 5,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Introduction & Learning Objectives",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### The Complete Mission Profile
Spaceflight is divided into distinct, sequentially locked flight regimes. Each phase is governed by strict aerodynamic parameters, energy states ($\Delta v$), and abort boundaries.

#### Learning Objectives:
- Identify key milestones during launch countdown and first-stage booster ascent.
- Define Maximum Dynamic Pressure (Max-Q) and orbital velocity staging.
- Explain orbital circularization and stationkeeping principles.
- Trace deorbit burns, hypersonic re-entry plasma formation, and terminal landing deceleration."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Phase 1 & 2: Launch Countdown & Atmospheric Ascent",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### From Pad to Orbit

#### Terminal Countdown & Ignition
At T-45 seconds, the autonomous flight computer assumes master sequencing. Cryogenic liquid oxygen (LOX) and rocket propellant (RP-1 or liquid methane/hydrogen) tanks are pressurized. At T-0, first-stage engines ignite, ramping up to full chamber pressure before hold-down clamps release.

#### Maximum Dynamic Pressure (Max-Q)
As the vehicle ascends through the troposphere, air density decreases exponentially while velocity increases linearly. The product of air density $\rho$ and velocity $v^2$ reaches its maximum:
$$q = \frac{1}{2} \rho v^2$$
This critical threshold, known as **Max-Q**, exerts peak mechanical stress on the rocket airframe. Engines are throttled back momentarily to reduce aerodynamic loads before throttling up once entering the thinner upper atmosphere.

#### Staging & Main Engine Cutoff (MECO)
First-stage booster engines shut down (MECO), and pneumatic/hydraulic pushers separate the booster from the upper stage. The vacuum-optimized second stage ignites to push the vehicle into orbital velocity."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Phase 3 & 4: Orbital Insertion & Operations",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Orbital Insertion & Circularization
To avoid plunging back into Earth's dense atmosphere, the second stage burns horizontally relative to the surface until orbital velocity ($v \approx 7.7\text{ km/s}$) is reached. Second Engine Cutoff (SECO) marks insertion into an elliptical transfer orbit, followed by a minor circularization burn.

#### Orbital Mechanics & Stationkeeping
- **Micro-drag:** Even in LOR/LEO (350-420 km), atmospheric trace gases produce drag, degrading orbital altitude by 50 to 100 meters per day. Periodic propulsion reboosts are required.
- **Rendezvous & Proximity Operations (RPO):** Counterintuitively, burning prograde (forward) in orbit raises the apogee and increases orbital period, causing the vehicle to move *slower* in angular velocity than vehicles below it."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Phase 5 & 6: Deorbit, Hypersonic Re-entry & Landing",
                    SectionType = "theory",
                    SortOrder = 4,
                    Content = @"### Returning Through the Fiery Veil

#### The Deorbit Burn
Half an orbit prior to the intended landing zone, the spacecraft performs a retrograde burn ($\Delta v \approx 100\text{ to }150\text{ m/s}$), lowering the perigee into Earth's upper atmosphere (Entry Interface at 122 km / 400,000 ft).

#### Atmospheric Re-entry & Plasma Sheath
Traveling at Mach 25 ($>27,000\text{ km/h}$), the blunt heat shield compresses atmospheric air ahead of it, creating a detached bow shock wave. Temperatures in the shock layer exceed **1,500°C to 3,000°C**. The extreme temperature ionizes atmospheric gases into glowing plasma, creating a communications blackout period lasting 4-7 minutes.

#### Terminal Deceleration & Touchdown
- **Drogue Parachutes:** Deploy at supersonic/transonic speeds (Mach 1.2, ~10 km altitude) to stabilize orientation and slow velocity.
- **Main Chutes:** Triple main parachutes open at 2,000 meters, slowing descent to approximately 6-8 m/s.
- **Touchdown:** Splashdown in oceanic recovery zones (Crew Dragon, Apollo) or cushioned land touchdowns utilizing retro-propulsive braking thrusters (Soyuz, Starliner)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **Max-Q:** Maximum dynamic pressure, the point of peak aerodynamic stress on the rocket structure.
- **MECO / SECO:** Main Engine Cutoff (Stage 1) / Second Engine Cutoff (Stage 2).
- **Delta-v ($\Delta v$):** The measure of impulse per unit mass needed to execute orbital maneuvers.
- **Entry Interface:** The arbitrary threshold (typically 122 km / 400,000 ft) where atmospheric drag begins decelerating the spacecraft.

### Scientific Citations & References
- NASA Flight Operations Directorate: *Ascent and Re-entry Flight Dynamics Manuals* ([NASA JSC](https://www.nasa.gov/johnson/))
- FAA Office of Commercial Space Transportation: *Orbital Re-entry and Safety Regulations*"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What does the aerospace term 'Max-Q' refer to during a rocket launch?",
                    Options = JsonSerializer.Serialize(new[] {
                        "The moment of maximum fuel consumption in the tanks",
                        "The point of maximum dynamic aerodynamic pressure acting on the vehicle airframe",
                        "The point when the rocket passes beyond the Earth's magnetic field",
                        "The maximum temperature of the engine exhaust nozzle"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Max-Q is the point in ascent where dynamic aerodynamic pressure (a function of atmospheric density and vehicle velocity squared) reaches its peak.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why does a radio communications blackout occur during atmospheric re-entry?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Solar flares block satellite transmissions",
                        "The extreme shock heating ionizes atmospheric gas into an electrically conductive plasma sheath that shields radio waves",
                        "The spacecraft's antennas are automatically retracted to prevent thermal damage",
                        "The ground stations are powered down during landing"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Hypersonic air compression ionizes air molecules around the heat shield into a dense envelope of plasma that blocks RF radio signals.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "In orbital mechanics, what burn direction is performed to lower perigee and initiate atmospheric re-entry?",
                    Options = JsonSerializer.Serialize(new[] { "Prograde (forward)", "Retrograde (backward against flight path)", "Radial Inward", "Out-of-plane normal" }),
                    CorrectAnswer = 1,
                    Explanation = "A retrograde burn fires thrusters opposite to the orbital velocity vector, shedding orbital energy and lowering the perigee into Earth's atmosphere.",
                    SortOrder = 3
                }
            }
        };
        return lesson;
    }

    private static Lesson CreateLesson06(Guid moduleId)
    {
        var lessonId = Guid.Parse("33333333-3333-3333-3333-333333333306");
        var lesson = new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 6,
            Title = "Mission Control Communication",
            Description = "Master the operational protocols, flight console disciplines, three-way readback communication standards, and GO/NO-GO polling used by NASA and international mission control centers.",
            Content = "Step inside the Mission Control Center (MCC) to explore flight controller roles, CAPCOM protocols, closed-loop communications, and high-stakes flight telemetry monitoring.",
            EstimatedDurationMinutes = 30,
            SortOrder = 6,
            IsPublished = true,
            Sections = new List<LessonSection>
            {
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "1. Introduction & Learning Objectives",
                    SectionType = "introduction",
                    SortOrder = 1,
                    Content = @"### The Nerve Center of Human Spaceflight
No astronaut flies alone. Every maneuver, procedure, and telemetry value is mirrored by teams of flight controllers at Mission Control Centers (such as NASA's Christopher C. Kraft Jr. Mission Control Center in Houston).

#### Learning Objectives:
- Identify key flight control console positions: Flight Director, CAPCOM, EECOM, FDO, GNC, SURGEON.
- Practice three-way closed-loop radio communication protocols.
- Understand GO / NO-GO launch and mission phase polling procedures.
- Learn aerospace brevity codes, phonetic alphabets, and Loss/Acquisition of Signal (LOS/AOS)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Anatomy of the Mission Control Center (MCC)",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Key Console Positions & Disciplines

#### Flight Director (FLIGHT)
Holds sole executive operational decision authority for ground control. The Flight Director leads the team of controllers, adjudicates disagreements, and commands vehicle aborts or mission modifications.

#### Capsule Communicator (CAPCOM)
By NASA tradition, usually an astronaut colleague who serves as the sole voice speaking directly to the crew in orbit over space-to-ground (S/G) voice loops. The CAPCOM translates technical jargon from back-room engineering teams into concise operational directives for the flight crew.

#### Flight Dynamics Officer (FDO / 'FIDO')
Calculates orbital trajectories, orbital insertion targets, rendezvous maneuvers, and abort trajectories.

#### Guidance, Navigation, and Control (GNC)
Monitors spacecraft attitude control, thruster firing telemetry, guidance computers, and inertial measurement units (IMUs).

#### Electrical, Environmental, and Consumables (EECOM / ECLSS)
Oversees vehicle power distribution, cabin atmosphere, water reserves, oxygen generation, and cooling loops.

#### Flight Surgeon (SURGEON)
Monitors astronaut vital signs, physiological metrics, radiation exposure, and crew medical safety."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Closed-Loop Communication & Readback Protocols",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Three-Way Radio Discipline
Under life-critical conditions, ambiguity causes disasters. NASA mandates closed-loop three-way communications for all operational switches and critical commands:

```
Sender (Ground):   'AstroBase, Houston. Set Main Bus B Tie Switch to OPEN.'
Receiver (Crew):   'Houston, AstroBase. Main Bus B Tie Switch to OPEN.'  <-- Full Readback
Sender (Ground):   'AstroBase, that is correct.'                         <-- Confirmation
```

#### Core Communications Rules:
1. **Identify recipient first, then sender:** 'Houston [recipient], AstroBase [caller].'
2. **Never truncate switches or numbers:** Read numeric parameters individually (e.g., 'One-Two-Decimal-Four' rather than 'Twelve point four').
3. **Phonetic Clarity:** Use standard NATO phonetic alphabets (Alpha, Bravo, Charlie) to eliminate acoustic distortion."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. GO / NO-GO Polling & Brevity Terminology",
                    SectionType = "theory",
                    SortOrder = 4,
                    Content = @"### Polling the Flight Room
Prior to major flight milestones (launch, TLI, docking, deorbit burn), the Flight Director conducts a voice poll across all flight control consoles:

> **FLIGHT:** 'Poll for Orbital Insertion. Booster?'  
> **BOOSTER:** 'GO.'  
> **FLIGHT:** 'FIDO?'  
> **FIDO:** 'GO.'  
> **FLIGHT:** 'EECOM?'  
> **EECOM:** 'GO.'  
> **FLIGHT:** 'CAPCOM, inform the crew they are GO for insertion.'

#### Essential Brevity Codes:
- **AOS (Acquisition of Signal):** Re-establishing telemetry and voice contact through ground stations or TDRS relay satellites.
- **LOS (Loss of Signal):** Temporary loss of communications when passing out of tracking satellite cones or entering lunar shadow.
- **Nominal:** All parameters operating within expected engineering tolerances.
- **Step-and-Verify:** Executing a checklist item by item with ground confirmation at each milestone."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **CAPCOM:** Capsule Communicator (voice link between crew and ground).
- **AOS / LOS:** Acquisition of Signal / Loss of Signal.
- **Three-Way Communication:** Sender instructions, receiver readback, and sender verification loop.
- **GO / NO-GO Poll:** Structured consensus check where each discipline asserts readiness or abort.

### Scientific Citations & References
- NASA Johnson Space Center: *Flight Operations Directorate Handbook: Console Operations Protocol* ([NASA JSC](https://www.nasa.gov/johnson/))
- Gene Kranz: *Failure Is Not an Option: Mission Control From Mercury to Apollo 13 and Beyond* (Simon & Schuster)"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Who typically serves as the primary voice communicator speaking directly to astronauts on space-to-ground audio loops?",
                    Options = JsonSerializer.Serialize(new[] { "The President", "The Flight Surgeon", "CAPCOM (Capsule Communicator)", "The Lead Flight Director" }),
                    CorrectAnswer = 2,
                    Explanation = "CAPCOM (Capsule Communicator), traditionally a fellow astronaut, is the designated sole voice speaking to the flight crew over space-to-ground loops.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What is the purpose of the mandatory three-way communication readback protocol in astronaut communications?",
                    Options = JsonSerializer.Serialize(new[] {
                        "To test the microphone battery levels",
                        "To verify beyond doubt that instructions were heard, understood, and checked before execution",
                        "To allow recording devices to translate between English and Russian",
                        "To fill required silence gaps in radio loops"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Three-way communication requires verbatim readback and ground verification so neither crew nor ground acts on a misunderstood command.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What do the acronyms 'AOS' and 'LOS' stand for in mission control tracking?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Angle of Steering / Line of Steering",
                        "Acquisition of Signal / Loss of Signal",
                        "Atmospheric Oxygen Sensor / Liquid Oxygen System",
                        "Ascent Orbital Stage / Lunar Orbital Stage"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "AOS stands for Acquisition of Signal (establishing communication) and LOS stands for Loss of Signal (losing communication).",
                    SortOrder = 3
                }
            }
        };
        return lesson;
    }
}

