using System.Text.Json;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Data;

public static class DbInitializerModule02
{
    public static async Task SeedModule02Async(ApplicationDbContext context, Guid courseId)
    {
        // Check if Module 02 already exists
        var existingModule2 = await context.TrainingModules
            .Include(m => m.Lessons)
                .ThenInclude(l => l.Sections)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.QuizQuestions)
            .Include(m => m.Lessons)
                .ThenInclude(l => l.PracticalExercises)
            .FirstOrDefaultAsync(m => m.ModuleNumber == 2 && m.CourseId == courseId);

        if (existingModule2 != null && existingModule2.Lessons.Count >= 7)
        {
            // Already seeded
            return;
        }

        var moduleId = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var module = existingModule2 ?? new TrainingModule
        {
            TrainingModuleId = moduleId,
            CourseId = courseId,
            ModuleNumber = 2,
            Title = "LIFE SUPPORT & SPACE HABITAT SYSTEMS",
            Description = "Learn how spacecraft and planetary habitats maintain safe and habitable environments for astronauts. Explore the engineering systems responsible for oxygen supply, carbon dioxide removal, water recovery, food production, thermal control, atmospheric pressure, habitat maintenance and electrical power.",
            Difficulty = "Intermediate / Foundation Engineering",
            EstimatedDurationMinutes = 300,
            IsPublished = true,
            CreatedAt = DateTime.UtcNow
        };

        if (existingModule2 == null)
        {
            context.TrainingModules.Add(module);
            await context.SaveChangesAsync();
        }

        var existingLessons = await context.Lessons
            .Where(l => l.TrainingModuleId == module.TrainingModuleId)
            .ToListAsync();

        if (existingLessons.Count < 7)
        {
            if (existingLessons.Any())
            {
                context.Lessons.RemoveRange(existingLessons);
                await context.SaveChangesAsync();
            }

            var lessons = CreateModule02Lessons(module.TrainingModuleId);
            context.Lessons.AddRange(lessons);
            await context.SaveChangesAsync();
        }
    }

    private static List<Lesson> CreateModule02Lessons(Guid moduleId)
    {
        return new List<Lesson>
        {
            CreateLesson01(moduleId),
            CreateLesson02(moduleId),
            CreateLesson03(moduleId),
            CreateLesson04(moduleId),
            CreateLesson05(moduleId),
            CreateLesson06(moduleId),
            CreateLesson07(moduleId)
        };
    }

    // LESSON 01: Oxygen Generation and Circulation
    private static Lesson CreateLesson01(Guid moduleId)
    {
        var lessonId = Guid.Parse("55555555-5555-5555-5555-555555555501");
        var labId = Guid.Parse("66666666-6666-6666-6666-666666666601");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 1,
            Title = "Oxygen Generation and Circulation",
            Description = "Explore the engineering systems that generate and circulate breathable oxygen in space habitats, including proton exchange membrane water electrolysis, partial pressure monitoring, and leak safeguards.",
            Content = "This lesson covers spacecraft oxygen generation architectures, electrolysis physics, distribution ducting, partial pressure sensors, and emergency supply mitigation.",
            EstimatedDurationMinutes = 45,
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
Human physiology requires a continuous, regulated supply of oxygen. In long-duration spaceflight, resupplying gaseous oxygen cylinders from Earth is prohibitively massive. Spacecraft utilize regenerative **Environmental Control and Life Support Systems (ECLSS)** that generate oxygen in orbit from recycled water.

#### Learning Objectives:
- Quantify human metabolic oxygen consumption rates in microgravity (~0.84 kg/day per astronaut).
- Understand the electrochemistry of water electrolysis ($2H_2O \rightarrow 2H_2 + O_2$).
- Analyze the architecture of the Oxygen Generation Assembly (OGA) and Proton Exchange Membrane (PEM) cell stacks.
- Explain oxygen partial pressure ($pO_2$) regulation and cabin ventilation principles.
- Identify failure modes including cell membrane drying, sensor drift, and catastrophic oxygen enrichment fire risks."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Electrochemistry: Water Electrolysis & the OGA",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Water Electrolysis Physics
The primary mechanism for in-situ oxygen generation on the International Space Station and future lunar habitats is water electrolysis. Electrical direct current (DC) splits purified deionized water into oxygen and hydrogen gases:

$$2H_2O\text{ (liquid)} + \text{Electrical Energy} \longrightarrow 2H_2\text{ (gas)} + O_2\text{ (gas)}$$

#### The Oxygen Generation Assembly (OGA) Cell Stack:
- **Proton Exchange Membrane (PEM):** Solid perfluorosulfonic acid polymer electrolyte separates the anode and cathode.
- **Anode Reaction:** Water is oxidized into oxygen gas, protons ($H^+$), and electrons ($e^-$):
  $$2H_2O \longrightarrow O_2 + 4H^+ + 4e^-$$
- **Cathode Reaction:** Protons migrate across the membrane to combine with electrons, forming hydrogen gas:
  $$4H^+ + 4e^- \longrightarrow 2H_2$$
- **Hydrogen Management:** The resulting $H_2$ gas is either vented into the vacuum of space or routed to the Sabatier reactor to produce additional water with carbon dioxide."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Oxygen Distribution & Atmospheric Partial Pressure",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Dalton's Law of Partial Pressures
The total cabin atmospheric pressure $P_{total}$ is the sum of partial pressures:
$$P_{total} = pO_2 + pN_2 + pCO_2 + pH_2O$$

In nominal sea-level equivalent spacecraft environments (e.g., ISS, Crew Dragon, Orion transit):
- **Total Pressure:** $101.3\text{ kPa}$ ($14.7\text{ psi}$)
- **Oxygen Partial Pressure ($pO_2$):** $21.3\text{ kPa}$ ($21.0\%$ composition)
- **Nitrogen Partial Pressure ($pN_2$):** $79.0\text{ kPa}$ (inert buffer gas)

```
Partial Pressure Operational Limits:
  < 16.0 kPa  --> HYPOXIA HAZARD (Cognitive impairment, loss of consciousness)
  19.5 - 23.1 kPa --> NOMINAL ASTRONAUT ENVELOPE
  > 25.0 kPa  --> FLAMMABILITY HAZARD (Extreme combustible material ignition risk)
```

#### Circulation & Forced Convection
In microgravity, warm exhaled gas does not rise because there is no natural buoyant convection. Without continuous forced-air ventilation via cabin fans and diffusers, an astronaut would suffocate in an exhaled bubble of carbon dioxide while sleeping."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Real-World Spacecraft Systems & Failure Modes",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### Engineering Applications & Flight Heritage
- **NASA ISS OGA (Node 3):** Capable of generating $5.4\text{ to }9.0\text{ kg}$ of $O_2$ per day, supporting a full expedition crew of 6 to 7 astronauts.
- **Russian Elektron-VM Unit (Zvezda):** Utilizes liquid potassium hydroxide (KOH) alkaline electrolysis as a secondary redundant system.
- **High-Pressure Oxygen Storage Tanks:** External titanium-lined composite overwrapped pressure vessels (COPVs) provide backup buffer reserves for airlock EVAs and launch/entry contingencies.

#### Common Failure Modes & Safeguards:
1. **Membrane Dehydration:** Insufficient water feed rate causes cell resistance to spike, triggering an automatic shutdown to prevent cell perforation.
2. **Combustible Hydrogen Leakage:** Cross-membrane sensor checks monitor hydrogen crossover; if $H_2$ concentration in the $O_2$ stream exceeds $2.0\%$, the stack is immediately purged with nitrogen.
3. **Oxygen Line Rupture:** High-rate line pressure drop detectors trigger shutoff valves within milliseconds to prevent rapid cabin hyperoxia."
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
- **OGA:** Oxygen Generation Assembly.
- **PEM:** Proton Exchange Membrane.
- **Partial Pressure ($pO_2$):** The portion of total atmospheric pressure exerted specifically by oxygen molecules.
- **Hypoxia / Hyperoxia:** Pathologically low or dangerously elevated concentrations of tissue oxygen.

### Scientific Citations & References
- NASA Marshall Space Flight Center: *Oxygen Generation Assembly Subsystem Engineering Manual* ([NASA ECLSS](https://www.nasa.gov/centers-and-facilities/marshall/))
- NASA Technical Reports Server: *Development of the International Space Station Oxygen Generation System* (NASA/TM-2008-215456)"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What chemical reaction takes place in the Oxygen Generation Assembly (OGA) to produce breathable oxygen?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Combustion of solid perchlorate candles",
                        "Direct current water electrolysis splitting liquid water into oxygen and hydrogen",
                        "Catalytic oxidation of cabin methane",
                        "Thermal decomposition of carbon dioxide into carbon and oxygen"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The OGA uses electrical current across a Proton Exchange Membrane (PEM) to split purified water into breathable oxygen and hydrogen gas.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why is forced fan circulation mandatory in an astronaut sleeping compartment in microgravity?",
                    Options = JsonSerializer.Serialize(new[] {
                        "To keep the cabin walls cold and prevent condensation",
                        "Because natural buoyancy convection does not occur, leading to a lethal pocket of exhaled CO2 around the astronaut's head",
                        "To prevent the spacesuit batteries from overheating",
                        "To distribute artificial gravity waves evenly through the module"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Without gravity-driven thermal buoyancy, warm exhaled gases do not rise. Without forced airflow, a sleeping astronaut would suffocate in a self-generated bubble of carbon dioxide.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What is the primary danger if the cabin oxygen partial pressure ($pO_2$) exceeds 25.0 kPa?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Rapid cabin structural decompression",
                        "Severe fire hazard where normally flame-resistant materials ignite easily and burn violently",
                        "Immediate nitrogen narcosis in the crew",
                        "Condensation freezing inside the ventilation diffusers"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "High oxygen concentrations dramatically accelerate combustion. Materials that are fire-resistant at nominal atmospheric levels ignite easily and burn violently in oxygen-enriched atmospheres.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = labId,
                    LessonId = lessonId,
                    ExerciseNumber = 1,
                    Title = "LAB 01 – Oxygen Supply Monitoring",
                    Scenario = "Telemetry alert in Node 3: The primary Oxygen Generation Assembly (OGA) stack voltage has surged to 2.45V per cell, causing automated current throttling. Oxygen generation has dropped by 45%, and cabin pO2 has declined to 18.2 kPa (approaching the 16.0 kPa hypoxia threshold). High-pressure reserve oxygen tanks are at 88% capacity.",
                    LearningObjective = "Diagnose OGA cell stack anomalies, activate emergency high-pressure oxygen bleed valves to stabilize cabin pO2, and execute safe diagnostic isolation.",
                    InitialConditions = JsonSerializer.Serialize(new
                    {
                        cabinPressureKpa = 101.3,
                        pO2Kpa = 18.2,
                        ogaStatus = "Degraded (Current Throttled)",
                        ogaCellVoltage = 2.45,
                        o2FlowRateKgDay = 2.1,
                        reserveTankPressureKpa = 24000,
                        warningLevel = "Caution"
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[]
                    {
                        new { id = "bleed_reserve", label = "Bleed High-Pressure Reserve O2 Tank", impact = "Immediately stabilizes pO2 to 21.0 kPa" },
                        new { id = "purge_oga_n2", label = "Purge OGA with Nitrogen & Recalibrate Feed Pump", impact = "Clears cell stack bubble blockage and restores nominal voltage" },
                        new { id = "isolate_cabin", label = "Seal Node 3 Ventilation Hatches", impact = "Prevents air mixing across modules" },
                        new { id = "boost_cabin_pressure", label = "Inject Raw Nitrogen Buffer Gas", impact = "Raises total pressure but further reduces oxygen fraction" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new
                    {
                        recommendedSequence = new[] { "bleed_reserve", "purge_oga_n2" },
                        targetpO2Min = 20.0,
                        targetpO2Max = 22.5,
                        passScore = 80
                    }),
                    SortOrder = 1
                }
            }
        };
    }

    // LESSON 02: Carbon Dioxide Removal
    private static Lesson CreateLesson02(Guid moduleId)
    {
        var lessonId = Guid.Parse("55555555-5555-5555-5555-555555555502");
        var labId = Guid.Parse("66666666-6666-6666-6666-666666666602");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 2,
            Title = "Carbon Dioxide Removal",
            Description = "Analyze the chemical and physical adsorption architectures used to eliminate toxic metabolic carbon dioxide from spacecraft cabins, including 4-bed molecular sieves and regenerable amine systems.",
            Content = "Study the physiological dangers of hypercapnia, molecular sieve adsorption cycles, regenerable amine swingbeds, non-dispersive infrared sensors, and valve failure protocols.",
            EstimatedDurationMinutes = 45,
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
                    Content = @"### Overview
Each human crew member produces approximately **$1.0\text{ kg}$ ($2.2\text{ lbs}$) of carbon dioxide ($CO_2$) per day** through cellular respiration. In a sealed spacecraft habitat, $CO_2$ accumulation is an existential threat that degrades cognitive performance long before oxygen starvation occurs.

#### Learning Objectives:
- Identify human physiological limits for carbon dioxide exposure and recognize signs of hypercapnia.
- Understand thermal swing adsorption using 4-Bed Molecular Sieve (CDRA) systems.
- Contrast regenerable zeolite molecular sieves with expendable Lithium Hydroxide (LiOH) canisters.
- Describe non-dispersive infrared (NDIR) optical $CO_2$ monitoring.
- Evaluate failure containment when desorb valves stick or beds saturate."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Physiological Limits: The Threat of Hypercapnia",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Hypercapnia and Spaceflight Limits
On Earth, outdoor $CO_2$ levels are approximately $420\text{ ppm}$ ($0.042\%$, or $0.3\text{ mmHg}$). Inside closed spacecraft, $CO_2$ levels are significantly higher:

```
CO2 Concentration Milestones:
  < 2.0 mmHg (~2,600 ppm)  --> NASA ISS Flight Goal (Reduces headache incidence)
  3.0 - 4.0 mmHg          --> Standard Caution Threshold
  > 7.6 mmHg (~1.0% conc) --> Visual disturbances, headache, impaired executive decision-making
  > 22.8 mmHg (~3.0% conc)--> Dyspnea, tachycardia, mental confusion
  > 38.0 mmHg (~5.0% conc)--> Lethal within hours without respiratory support
```

In microgravity, fluid shifts toward the head appear to make the neurovestibular and ocular systems even more sensitive to elevated $CO_2$, increasing the severity of Spaceflight-Associated Neuro-ocular Syndrome (SANS)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Carbon Dioxide Removal Assembly (CDRA) Architecture",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### The 4-Bed Molecular Sieve (4BMS) Cycle
The NASA Carbon Dioxide Removal Assembly (CDRA) operates on a continuous, four-step cyclic adsorption/desorption loop utilizing two pairs of beds:

1. **Desiccant Bed (Silica Gel & 13X Zeolite):** Air passes through first to remove all water vapor, as moisture irreversibly poisons the downstream $CO_2$ sorbent.
2. **CO2 Sorbent Bed (5A Synthetic Zeolite):** Dry air flows through microscopic crystalline pores that selectively capture $CO_2$ molecules by physical adsorption.
3. **Thermal Desorption:** While Bed A is actively scrubbing cabin air, Bed B is heated to **$175^\circ\text{C}$ ($350^\circ\text{F}$)** and exposed to space vacuum, driving off concentrated $CO_2$ gas.
4. **Moisture Re-adsorption:** The clean, dry air is directed back through the desiccant bed to recover moisture before returning to the cabin."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Regenerable Amines & Expendable Sorbents",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### Emerging and Expendable Technologies

#### Amine Swingbed Systems (CAMRAS)
Modern exploration spacecraft (e.g., Orion capsule) utilize solid amine resin beads:
- **Operation:** Solid amine beads absorb both $CO_2$ and water vapor simultaneously without requiring upstream desiccant beds.
- **Swing Cycle:** Alternates every 12 to 15 minutes between cabin adsorption and vacuum desorption, significantly reducing electrical heater power.

#### Lithium Hydroxide (LiOH) Expendables
Used on Apollo, Space Shuttle, and modern emergency backup lockers:
$$2LiOH + CO_2 \longrightarrow Li_2CO_3 + H_2O + \text{Heat}$$
- **Advantage:** Completely passive, zero moving parts, works during total electrical blackouts.
- **Disadvantage:** Non-regenerable. Every kilogram of LiOH used must be launched from Earth."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **CDRA:** Carbon Dioxide Removal Assembly.
- **Hypercapnia:** Toxic accumulation of carbon dioxide in the blood.
- **Zeolite (5A / 13X):** Synthetic crystalline aluminosilicates with uniform microscopic pore structures that trap molecules.
- **NDIR Sensor:** Non-Dispersive Infrared optical spectrometer measuring $CO_2$ absorption bands at $4.26\ \mu\text{m}$.

### Scientific Citations & References
- NASA Johnson Space Center: *Design and Development of the International Space Station Carbon Dioxide Removal Assembly* ([NASA JSC](https://www.nasa.gov/johnson/))
- SAE International Aerospace Technical Paper: *Spacecraft Cabin Atmosphere Carbon Dioxide Removal Technologies Review* (SAE 2017-01-2139)"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why must cabin air be stripped of humidity before entering the 5A zeolite bed in a CDRA system?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Water vapor causes the air to freeze in the vacuum lines",
                        "Water molecules preferentially bind to the zeolite pore sites, preventing carbon dioxide from adsorbing",
                        "Water turns the carbon dioxide into corrosive nitric acid",
                        "Humidity triggers false fire alarms in the optical sensors"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Zeolite 5A has a stronger chemical affinity for polar water molecules than for carbon dioxide. If humid air enters, water occupies all adsorption sites and completely halts CO2 scrubbing.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What physical mechanism allows the CDRA sorbent bed to release its trapped carbon dioxide during regeneration?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Washing the bed with liquid nitrogen",
                        "Heating the bed to ~175°C while exposing it to the vacuum of space",
                        "Pressurizing the bed to 300 atmospheres",
                        "Exposing the sorbent to intense ultraviolet laser pulses"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Thermal vacuum desorption heats the zeolite to approximately 175°C and vents the chamber to space vacuum, breaking the physical adsorption bonds and expelling the CO2.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What is the primary operational disadvantage of using Lithium Hydroxide (LiOH) canisters for long-duration deep space exploration?",
                    Options = JsonSerializer.Serialize(new[] {
                        "They consume more than 5 kW of electrical power",
                        "They are non-regenerable consumables that add massive resupply weight penalties on long missions",
                        "They produce toxic carbon monoxide gas as a byproduct",
                        "They only operate in zero-gravity environments"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "LiOH is expendable; once the chemical reaction completes, the canister is depleted. On a multi-year Mars mission, the mass of expendable canisters would be prohibitively heavy.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = labId,
                    LessonId = lessonId,
                    ExerciseNumber = 2,
                    Title = "LAB 02 – CO2 Removal System",
                    Scenario = "Telemetry warning in the Columbus module: CDRA Bed B vacuum desorb valve (Valve 104) has failed to actuate into the open position. Bed B is failing to regenerate, while Bed A has reached 92% sorbent saturation. Cabin CO2 partial pressure has climbed from 2.1 mmHg to 4.5 mmHg (elevated above caution threshold).",
                    LearningObjective = "Identify desorb valve actuator failure, execute emergency bypass to the redundant Amine Swingbed, and initiate manual valve heater thermal cycles.",
                    InitialConditions = JsonSerializer.Serialize(new
                    {
                        cabinCO2MmHg = 4.5,
                        bedASaturationPct = 92,
                        bedBDesorbValve = "Stuck Closed",
                        bedBTemperatureC = 175,
                        backupAmineStatus = "Standby Ready",
                        crewHeadacheIncidence = "Reported by 2 crew members"
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[]
                    {
                        new { id = "activate_amine_backup", label = "Activate Backup Amine Swingbed System", impact = "Immediately engages 1.2 kg/day CO2 scrubbing capacity" },
                        new { id = "cycle_desorb_valve_power", label = "Cycle CDRA Valve 104 Actuator Circuit Breaker", impact = "Attempts to unseat mechanically jammed valve" },
                        new { id = "install_emergency_lioh", label = "Mount LiOH Canister in Center Ventilation Loop", impact = "Provides consumable chemical absorption backup" },
                        new { id = "increase_cabin_ventilation", label = "Boost Inter-Module Ventilation (IMV) Fan Speed", impact = "Mixes air across modules to prevent localized CO2 pocketing" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new
                    {
                        recommendedSequence = new[] { "activate_amine_backup", "increase_cabin_ventilation", "cycle_desorb_valve_power" },
                        targetCO2Max = 3.0,
                        passScore = 85
                    }),
                    SortOrder = 2
                }
            }
        };
    }

    // LESSON 03: Water Recovery and Recycling
    private static Lesson CreateLesson03(Guid moduleId)
    {
        var lessonId = Guid.Parse("55555555-5555-5555-5555-555555555503");
        var labId = Guid.Parse("66666666-6666-6666-6666-666666666603");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 3,
            Title = "Water Recovery and Recycling",
            Description = "Master the closed-loop water recovery architectures that purify urine, sweat, and condensation into ultra-pure drinking water using vacuum distillation, catalytic oxidation, and conductivity verification.",
            Content = "Explore spacecraft water mass balances, the Urine Processor Assembly (UPA), Water Processor Assembly (WPA), vacuum rotary distillation, catalytic oxidation, and recovery efficiency metrics.",
            EstimatedDurationMinutes = 45,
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
                    Content = @"### Overview
Water is the heaviest consumable required for human spaceflight. Each astronaut consumes approximately **$2.5\text{ to }3.5\text{ liters}$ ($5.5\text{ to }7.7\text{ lbs}$) of water daily** for drinking, food rehydration, and hygiene. To survive years in deep space without resupply, spacecraft must recover **over $95\%$ of all wastewater**.

#### Learning Objectives:
- Model the daily crew water mass balance (intake vs wastewater output).
- Understand the mechanics of the Urine Processor Assembly (UPA) and rotary vacuum distillation.
- Analyze the Water Processor Assembly (WPA) catalytic oxidation and particulate filtration train.
- Calculate water recovery efficiency: $\text{Efficiency} = (\text{Recovered Water} / \text{Input Water}) \times 100\%$.
- Explain microbial biocide dosing and online electrical conductivity monitoring."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Spacecraft Water Mass Balance",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Mass Budget per Astronaut per Day
```
WATER INPUTS:
  Hydration (Drinking):         ~2.0 Liters
  Food Rehydration:             ~0.8 Liters
  Hygiene / Wipe-down:          ~0.4 Liters
  -----------------------------------------
  TOTAL INTAKE REQUIRED:        ~3.2 Liters / person / day

RECOVERABLE WASTEWATER OUTPUTS:
  Urine:                        ~1.5 Liters
  Humidity Condensate (Sweat):  ~1.8 Liters
  Oral Hygiene & Washwater:     ~0.3 Liters
  -----------------------------------------
  TOTAL RECOVERABLE STREAM:     ~3.6 Liters / person / day
```

Because metabolic oxidation of food carbohydrates ($C_6H_{12}O_6 + 6O_2 \rightarrow 6CO_2 + 6H_2O$) creates metabolic water inside the body, a closed habitat can actually achieve net-positive water production if recovery efficiency exceeds **$98\%$**."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Urine Processor Assembly (UPA) & Vacuum Distillation",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Rotary Vapor Compression Distillation
Raw human urine contains concentrated urea, inorganic salts, and organic acids that foul conventional filtration membranes. The UPA utilizes **Vapor Compression Distillation (VCD)**:

1. **Chemical Pre-treatment:** Urine is dosed with chromium trioxide/sulfuric acid or alternate organic acids to suppress microbial growth and prevent urea from converting into volatile ammonia gas ($NH_3$).
2. **Vacuum Distillation:** Under a partial vacuum of **$5.0\text{ kPa}$ ($0.7\text{ psi}$)**, water boils at just **$35^\circ\text{C}$ ($95^\circ\text{F}$)**, dramatically saving electrical heating power.
3. **Centrifugal Phase Separation:** Because steam and boiling liquid do not separate naturally in weightlessness, the distillation chamber rotates at 250 RPM to centrifuge dense brine to the outer walls while pulling pure water vapor through a center compressor."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Water Processor Assembly (WPA) & Quality Control",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### Catalytic Oxidation & Mineral Polish
Distillate from the UPA joins atmospheric humidity condensation in the Water Processor Assembly (WPA):
- **Particulate Filtration:** Removes suspended hair, skin flakes, and particulates down to $0.5\ \mu\text{m}$.
- **Multifiltration Beds:** Activated carbon and ion exchange resins capture volatile organic carbon (VOCs) and inorganic ions.
- **Catalytic Reactor:** Heats water to **$135^\circ\text{C}$ ($275^\circ\text{F}$)** at high pressure in the presence of oxygen and a noble metal catalyst, completely oxidizing residual organic contaminants into harmless $CO_2$ and water.
- **Biocide Impregnation:** Iodine (NASA standard) or silver ions (ESA/Roscosmos standard) are added at $1-2\text{ mg/L}$ to prevent bacterial biofilm formation in storage tanks.

#### Water Quality Verification
Online electrical conductivity sensors monitor ionic purity. NASA flight rules dictate that drinking water conductivity must remain below **$0.5\ \mu\text{S/cm}$** (purer than terrestrial bottled municipal water)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **UPA:** Urine Processor Assembly.
- **WPA:** Water Processor Assembly.
- **Vapor Compression Distillation (VCD):** Vacuum distillation utilizing centrifugal rotation for phase separation in microgravity.
- **Electrical Conductivity:** Measure of dissolved ionic impurities in water (expressed in microSiemens per centimeter, $\mu\text{S/cm}$).
- **Recovery Efficiency:** Ratio of purified water yield relative to total input wastewater mass.

### Scientific Citations & References
- NASA Marshall Space Flight Center: *Status of the Regenerative ECLSS Water Recovery System* (NASA/TM-20205008544)
- Environmental Protection Agency (EPA): *Standards for Spacecraft Water Quality Specifications*"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why must water distillation in the Urine Processor Assembly (UPA) be performed inside a rotating centrifuge in space?",
                    Options = JsonSerializer.Serialize(new[] {
                        "To generate friction that boils the water without heaters",
                        "Because steam and boiling liquid do not separate by density in weightlessness, requiring artificial centrifugal gravity",
                        "To grind up crystalline salt deposits into fine sand",
                        "To align water molecules with the spacecraft's magnetic field"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "In microgravity, bubbles do not rise and liquid does not settle. A rotating distillation drum provides centrifugal acceleration to separate boiling brine from pure water vapor.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "If a life-support system collects 150 liters of total wastewater and successfully recovers 144 liters of potable drinking water, what is the recovery efficiency?",
                    Options = JsonSerializer.Serialize(new[] { "88.0%", "92.5%", "96.0%", "98.5%" }),
                    CorrectAnswer = 2,
                    Explanation = "Recovery efficiency = (144 L / 150 L) * 100 = 96.0%.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What physical property is continuously measured in the Water Processor Assembly (WPA) to ensure processed water is free of dissolved mineral ions?",
                    Options = JsonSerializer.Serialize(new[] { "Viscosity", "Electrical conductivity (μS/cm)", "Turbidity index", "Surface tension" }),
                    CorrectAnswer = 1,
                    Explanation = "Electrical conductivity directly measures the concentration of dissolved ions in the water. Highly purified water has extremely low conductivity (<0.5 μS/cm).",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = labId,
                    LessonId = lessonId,
                    ExerciseNumber = 3,
                    Title = "LAB 03 – Water Recycling Challenge",
                    Scenario = "Water Recovery System (WRS) diagnostic: Raw wastewater storage tank is at 84% capacity. The Urine Processor Assembly (UPA) vacuum compressor pressure has drifted upward to 12.0 kPa (nominal is 5.0 kPa), reducing distillation yield to 68%. Meanwhile, downstream product water conductivity has spiked to 1.6 μS/cm (exceeding the 0.5 μS/cm potable limit).",
                    LearningObjective = "Diagnose vacuum distillation pressure anomalies, redirect non-potable water into the reprocessing loop, and optimize filtration throughput.",
                    InitialConditions = JsonSerializer.Serialize(new
                    {
                        wastewaterTankPct = 84,
                        upaBoilingPressureKpa = 12.0,
                        currentYieldPct = 68.0,
                        productConductivityMicroS = 1.6,
                        potableStorageLiters = 420,
                        reprocessLoopActive = false
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[]
                    {
                        new { id = "divert_to_reprocess", label = "Divert Effluent to Reprocessing Recycle Loop", impact = "Protects potable storage tanks from contamination" },
                        new { id = "cycle_vacuum_compressor", label = "Purge Vacuum Pump & Increase RPM", impact = "Restores distillation pressure to 5.0 kPa and yield to 94%" },
                        new { id = "replace_multifiltration_bed", label = "Switch to Secondary Multifiltration Ion Bed", impact = "Restores electrical conductivity below 0.3 μS/cm" },
                        new { id = "dump_wastewater_overboard", label = "Vent Wastewater Overboard to Space Vacuum", impact = "Irreversibly loses irreplaceable mission water reserves" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new
                    {
                        recommendedSequence = new[] { "divert_to_reprocess", "cycle_vacuum_compressor", "replace_multifiltration_bed" },
                        targetConductivityMax = 0.5,
                        targetYieldMin = 90.0,
                        passScore = 85
                    }),
                    SortOrder = 3
                }
            }
        };
    }

    // LESSON 04: Food Production and Storage
    private static Lesson CreateLesson04(Guid moduleId)
    {
        var lessonId = Guid.Parse("55555555-5555-5555-5555-555555555504");
        var labId = Guid.Parse("66666666-6666-6666-6666-666666666604");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 4,
            Title = "Food Production and Storage",
            Description = "Explore the nutritional science of astronaut diets, food preservation techniques, and bio-regenerative life support through hydroponic space greenhouses and controlled-environment agriculture.",
            Content = "Analyze caloric requirements, vitamin degradation over 3-year missions, freeze-dried storage, microgravity plant biology, hydroponic nutrient delivery, and spectrum-tuned LED growth arrays.",
            EstimatedDurationMinutes = 45,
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
                    Content = @"### Overview
On missions beyond low Earth orbit (such as human expeditions to Mars requiring 2.5 to 3 years), packaged food supplies degrade in nutritional value and flavor. **Bioregenerative Life Support Systems (BLSS)** combine physical-chemical engineering with living plant crops to produce fresh biomass, consume $CO_2$, and regenerate oxygen.

#### Learning Objectives:
- Identify astronaut daily caloric and nutritional baselines (~2,800 to 3,200 kcal/day).
- Compare freeze-drying, retort pouch thermostabilization, and irradiation preservation.
- Understand how microgravity affects plant growth, gravitropism, and root fluid transport.
- Explain hydroponic nutrient film techniques (NFT) and porous media water delivery.
- Evaluate optimal LED photosynthetically active radiation (PAR) spectra for space crops."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Space Nutrition & Packaged Food Storage",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### The 3-Year Shelf Life Challenge
Food flown on the Space Station is pre-packaged and shelf-stable at room temperature:
- **Freeze-Dried (Lyophilized):** Water is removed by sublimation under vacuum; lightweight and rehydrated with hot water (e.g., scrambled eggs, stews).
- **Thermostabilized (Retort Pouches):** Heat-processed in flexible aluminum-polymer pouches like military MREs (e.g., meats, fish).
- **Intermediate Moisture:** Reduced water activity ($a_w$) inhibits mold and bacterial replication (e.g., dried fruits, jerky).

#### Nutritional Degradation:
Over a 36-month timeline, ambient spacecraft radiation and chemical oxidation degrade critical micronutrients—specifically **Vitamin C, Vitamin B1 (Thiamine), Vitamin B12, and Potassium**. Fresh crop supplementation is essential to prevent scurvy and immune degradation on interplanetary transit."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Plant Growth Physics in Microgravity",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Gravitropism vs Phototropism
On Earth, roots sense gravity via dense starch-filled statoliths in root cap cells (**gravitropism**), growing downward, while shoots grow upward toward light (**phototropism**).

In microgravity:
- **Light Guides Shoots:** Without a gravity vector, plants rely entirely on directional light arrays to orient stem and leaf growth.
- **Root Water Confinement:** Liquid water does not drain through soil in microgravity; capillary forces cause water to cling to roots, creating an anaerobic barrier that rapidly drowns root tissues.
- **Porous Substrate Delivery:** Systems like NASA's **Veggie** and the **Advanced Plant Habitat (APH)** deliver water and dissolved nutrients through porous ceramic arcillite clay pillows or pressurized capillary wicks."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Controlled-Environment Agriculture & LED Spectra",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### Optimizing Photosynthetically Active Radiation (PAR)
Plants do not absorb all wavelengths of solar radiation equally. Photosynthetic chlorophyll $a$ and $b$ absorb primarily in the red and blue bands:

- **Red Light (660 nm):** Matches peak chlorophyll absorption, driving efficient biomass accumulation and stem elongation.
- **Blue Light (450 nm):** Regulates stomatal aperture opening, leaf thickness, and prevents plant stretching (etiolation).
- **Far-Red Light (730 nm):** Enhances photochemical efficiency through the Emerson effect.
- **Green Light (530 nm):** Added in small proportions (10%) to penetrate dense crop canopies and allow human crew members to visually inspect plants for disease and pest discoloration.

#### Crop Selection Criteria:
Target space crops include dwarf wheat, dwarf tomatoes, radishes, soybeans, and red romaine lettuce (flown on ISS Veggie)."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **BLSS:** Bioregenerative Life Support System.
- **PAR:** Photosynthetically Active Radiation (spectral waveband from 400 to 700 nm).
- **Gravitropism / Phototropism:** Directional growth response to gravity or light stimuli respectively.
- **Nutrient Film Technique (NFT):** Hydroponic cultivation where roots absorb a continuous thin film of nutrient solution.

### Scientific Citations & References
- NASA Kennedy Space Center: *Advanced Plant Habitat (APH) Science Architecture* ([NASA KSC](https://www.nasa.gov/centers-and-facilities/kennedy/))
- Frontiers in Plant Science: *Plant Growth in Space: Environmental Challenges and Technical Solutions* (Front. Plant Sci. 2021)"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "How do plant shoots orient their upward growth in the absence of gravity aboard an orbital space habitat?",
                    Options = JsonSerializer.Serialize(new[] {
                        "They grow perpendicular to the spacecraft's magnetic shielding",
                        "They rely exclusively on positive phototropism, orienting directly toward the LED light source",
                        "They track acoustic vibrations from the habitat fans",
                        "They grow randomly in all directions like moss"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Without gravity to guide root/shoot orientation, plants rely on phototropism: shoots grow directly toward directional light arrays, while roots grow away from the light into the root pillow.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why are specific Red (660 nm) and Blue (450 nm) LED wavelengths prioritized in space plant chambers?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Red and blue light wavelengths match the peak photon absorption bands of chlorophyll a and b",
                        "They use less electricity than infrared emitters",
                        "Red light prevents astronaut night blindness while blue light kills mold",
                        "They generate heat that boils off excess humidity"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Chlorophyll pigments absorb photons most efficiently at 660 nm (red) and 450 nm (blue). Targeting these precise wavelengths maximizes biomass production per watt of electrical power.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What physical danger threatens plant roots if excessive liquid water is delivered in microgravity?",
                    Options = JsonSerializer.Serialize(new[] {
                        "The root pillow explodes from hydraulic pressure",
                        "Capillary forces cause a thick film of water to cling to the roots, suffocating them through lack of oxygen (hypoxia)",
                        "Water causes the roots to instantly freeze",
                        "Excess water dissolves the ceramic clay particles into toxic gas"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Without gravity drainage, water coats the root system via surface tension, forming an airless liquid barrier that prevents oxygen exchange and leads to root suffocation.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = labId,
                    LessonId = lessonId,
                    ExerciseNumber = 4,
                    Title = "LAB 04 – Space Greenhouse Management",
                    Scenario = "Plant growth chamber alert in Advanced Plant Habitat: The red romaine lettuce crop at Day 18 of growth shows chlorosis (yellowing leaves) and wilt. Chamber telemetry indicates root zone moisture is over-saturated at 95% (asphyxiating roots), while nutrient reservoir pH has dropped to 4.4 (causing severe nutrient lockout). Lighting photoperiod is currently set to 24h continuous.",
                    LearningObjective = "Adjust hydroponic reservoir chemistry, balance moisture delivery to prevent root hypoxia, and configure optimum PAR photoperiod cycles.",
                    InitialConditions = JsonSerializer.Serialize(new
                    {
                        cropSpecies = "Outredgeous Red Romaine",
                        growthDay = 18,
                        rootMoisturePct = 95,
                        nutrientPh = 4.4,
                        photoperiodHours = 24,
                        ledRedRatio = 0.5,
                        ledBlueRatio = 0.1,
                        healthIndex = "Degraded (Chlorosis)"
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[]
                    {
                        new { id = "buffer_ph_neutral", label = "Inject Potassium Hydroxide (KOH) Buffer to pH 5.8-6.2", impact = "Restores micronutrient solubility and root uptake" },
                        new { id = "reduce_irrigation_cycle", label = "Reduce Capillary Mist Frequency to 60% Duty Cycle", impact = "Areates the root zone and relieves hypoxic drowning" },
                        new { id = "set_photoperiod_16_8", label = "Set 16h Light / 8h Dark Photoperiod Cycle", impact = "Allows dark-cycle cellular respiration and carbohydrate translocation" },
                        new { id = "increase_co2_enrichment", label = "Enrich Chamber CO2 to 1,200 ppm", impact = "Accelerates photosynthetic Calvin cycle efficiency" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new
                    {
                        recommendedSequence = new[] { "buffer_ph_neutral", "reduce_irrigation_cycle", "set_photoperiod_16_8" },
                        targetPhMin = 5.5,
                        targetPhMax = 6.5,
                        targetMoistureMax = 75,
                        passScore = 85
                    }),
                    SortOrder = 4
                }
            }
        };
    }

    // LESSON 05: Temperature and Pressure Regulation
    private static Lesson CreateLesson05(Guid moduleId)
    {
        var lessonId = Guid.Parse("55555555-5555-5555-5555-555555555505");
        var labId = Guid.Parse("66666666-6666-6666-6666-666666666605");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 5,
            Title = "Temperature and Pressure Regulation",
            Description = "Master the active thermal control loops, counter-flow heat exchangers, external radiators, and cabin pressure leak containment systems that protect habitats from extreme space environments.",
            Content = "Explore internal water loops (ITCS), external ammonia loops (ETCS), radiator louvers, cabin pressure management (101.3 kPa vs 56.5 kPa), leak rate calculations, and emergency decompression response.",
            EstimatedDurationMinutes = 45,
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
                    Content = @"### Overview
Spacecraft orbit through a brutal thermodynamic vacuum. In orbital sunlight, external hull temperatures climb past **$+121^\circ\text{C}$ ($+250^\circ\text{F}$)**, while in orbital shadow they plunge to **$-157^\circ\text{C}$ ($-250^\circ\text{F}$)**. Concurrently, avionics racks and crew metabolic heat continuously generate kilowatts of thermal energy that cannot dissipate into vacuum without active radiators.

#### Learning Objectives:
- Model the internal and external thermal loads acting on a space habitat.
- Contrast safe internal water coolant loops (ITCS) with external anhydrous ammonia loops (ETCS).
- Explain heat dissipation via radiation using the Stefan-Boltzmann law ($q = \epsilon \sigma A T^4$).
- Understand cabin pressure regulation (101.3 kPa sea-level baseline vs 56.5 kPa Exploration Atmosphere).
- Calculate cabin decompression leak rates ($\frac{dP}{dt}$) and evaluate hatch isolation protocols."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Active Thermal Control: ITCS & ETCS",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Two-Loop Heat Transport Architecture
Because toxic chemicals must never enter the astronaut breathing volume, thermal management is divided into two physically separated loops:

#### 1. Internal Thermal Control System (ITCS)
- **Coolant:** Ultra-pure, non-toxic liquid water with silver microbial inhibitors.
- **Function:** Circulates through cold plates mounted behind electronics computers, science experiment racks, and cabin air heat exchangers, absorbing excess heat at $4^\circ\text{C}$ to $18^\circ\text{C}$.

#### 2. External Thermal Control System (ETCS)
- **Coolant:** Liquid anhydrous ammonia ($NH_3$). Ammonia has a low freezing point ($-77^\circ\text{C}$) and high latent heat capacity, but is highly toxic.
- **Counter-Flow Heat Exchanger:** Located outside the habitable hull. ITCS water passes through titanium plates to transfer heat into the ETCS ammonia loop without the two fluids ever touching.
- **Radiator Panels:** Ammonia pumps circulate heated coolant to external deployable radiators that radiate infrared heat into the 3 Kelvin sink of deep space."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Radiative Heat Transfer & Multi-Layer Insulation",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Physics of Thermal Radiation
In vacuum, conduction and convection cannot transfer heat to the environment. All heat rejection occurs via electromagnetic thermal radiation governed by the **Stefan-Boltzmann Law**:
$$Q = \epsilon \sigma A (T_{rad}^4 - T_{space}^4)$$
Where:
- $\epsilon$ is surface emissivity (radiator coatings maximize $\epsilon \approx 0.91$).
- $\sigma$ is the Stefan-Boltzmann constant ($5.67 \times 10^{-8}\text{ W/m}^2\text{K}^4$).
- $A$ is radiator surface area.
- $T_{rad}$ is radiator absolute temperature in Kelvin.

#### Multi-Layer Insulation (MLI)
Non-radiating surfaces of the habitat are wrapped in reflective thermal blankets consisting of 15 to 40 alternating layers of aluminized Mylar/Kapton separated by Dacron scrim nets, reflecting over **$95\%$ of solar radiation**."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Cabin Pressure & Decompression Leak Response",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### Atmospheric Pressure Architectures
- **Standard Baseline (ISS / Starliner):** $101.3\text{ kPa}$ ($14.7\text{ psi}$), $21\%\ O_2$, $79\%\ N_2$. Matches terrestrial sea-level; requires zero pre-breathe protocol for general habitat operations.
- **Exploration Atmosphere (Gateway / Lunar Habitat):** $56.5\text{ kPa}$ ($8.2\text{ psi}$), $34\%\ O_2$, $66\%\ N_2$. Reduces structural mass and allows rapid EVA spacewalk egress with minimal pre-breathe time.

#### Decompression Leak Diagnostics ($\Delta P / \Delta t$)
When an MMOD micro-puncture occurs, pressure drops exponentially:
$$P(t) = P_0 e^{-(C_d A \sqrt{\gamma R T} / V) t}$$
- Ultrasonic acoustic sensors detect the high-frequency hiss ($40\text{ kHz}$) of gas escaping into vacuum.
- If leak rate exceeds threshold ($>0.5\text{ kPa/min}$), crew members immediately retreat to the Soyuz/Dragon spacecraft or sequentially close inter-module hatches to isolate the breached compartment."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **ITCS / ETCS:** Internal / External Thermal Control System.
- **Stefan-Boltzmann Law:** Physical law determining thermal radiation power as a function of surface temperature to the fourth power ($T^4$).
- **MLI:** Multi-Layer Insulation blankets.
- **MMOD:** Micrometeoroid and Orbital Debris.
- **Time to Reserve:** The calculated duration remaining before cabin pressure falls below the minimum human survivability threshold (typically 45 kPa).

### Scientific Citations & References
- NASA Glenn Research Center: *Spacecraft Thermal Control Systems Handbook* ([NASA GRC](https://www.nasa.gov/centers-and-facilities/glenn/))
- NASA Technical Paper: *Exploration Atmosphere: Safe Human Operations at Reduced Pressure and Elevated Oxygen* (NASA/TP-2013-217377)"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why is water used inside the cabin cooling loop (ITCS) while anhydrous ammonia is used in the external radiator loop (ETCS)?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Water is non-toxic if a pipe leaks inside the breathing volume, whereas ammonia is toxic but will not freeze in the deep cold of external space",
                        "Water conducts heat faster than any other chemical known to physics",
                        "Ammonia reacts with aluminum to create electrical voltage",
                        "Water is too heavy to pump outside the spacecraft hull"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Safety is paramount: water is non-toxic to the crew inside the habitat. Outside, ammonia's low freezing point (-77°C) prevents radiator lines from freezing in orbital shadow.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "According to the Stefan-Boltzmann law, if the absolute temperature of a spacecraft radiator panel is doubled, by what factor does its heat radiation rate increase?",
                    Options = JsonSerializer.Serialize(new[] { "2 times", "4 times", "8 times", "16 times" }),
                    CorrectAnswer = 3,
                    Explanation = "Thermal radiation power is proportional to temperature to the fourth power (T^4). Doubling temperature increases radiant power by 2^4 = 16 times.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What is the primary operational procedure executed by flight crews when a high-rate hull decompression leak cannot be immediately patched?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Vent all cabin oxygen into the vacuum of space",
                        "Sequentially close inter-module pressure hatches to isolate the punctured compartment",
                        "Turn off all life support computers to save power",
                        "Fire the main orbital engine to decelerate into Earth's atmosphere"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Hatch closure isolates the leaking module from the rest of the habitat, preserving the atmospheric pressure and survival of the remaining compartments.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = labId,
                    LessonId = lessonId,
                    ExerciseNumber = 5,
                    Title = "LAB 05 – Thermal and Pressure Control",
                    Scenario = "Double telemetry anomaly in Destiny Laboratory: External Thermal Control Loop A ammonia pump discharge pressure drops from 340 kPa to 110 kPa (pump cavitation). Cabin heat exchanger inlet temperature climbs to 25.8°C. Simultaneously, ultrasonic acoustic sensors detect a hull micro-meteoroid pinhole leak with pressure decaying at 0.38 kPa/min (Time to Reserve: 42 minutes).",
                    LearningObjective = "Switch to redundant thermal loop pumps, analyze pressure decay curves, pinpoint acoustic leak signatures, and execute module isolation protocols.",
                    InitialConditions = JsonSerializer.Serialize(new
                    {
                        cabinPressureKpa = 98.4,
                        leakRateKpaPerMin = 0.38,
                        timeToReserveMin = 42,
                        itcsWaterTempC = 25.8,
                        etcsPumpAPressureKpa = 110,
                        etcsPumpBStatus = "Standby Nominal",
                        ultrasonicSensorModule = "Destiny Lab Bulkhead 4"
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[]
                    {
                        new { id = "switch_etcs_pump_b", label = "Engage Redundant ETCS Ammonia Pump B", impact = "Restores external coolant circulation and brings temperatures down to 18°C" },
                        new { id = "deploy_ultrasonic_patch", label = "Apply External/Internal Adhesive Patch Clamp to Bulkhead 4", impact = "Completely seals pinhole leak and stops atmospheric decay" },
                        new { id = "seal_destiny_hatches", label = "Isolate Destiny Module Hatches", impact = "Protects Node 1 and Node 2 from pressure loss if patch fails" },
                        new { id = "vent_ammonia_loop", label = "Vent Ammonia Loop into Vacuum", impact = "Causes catastrophic total loss of habitat cooling" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new
                    {
                        recommendedSequence = new[] { "switch_etcs_pump_b", "deploy_ultrasonic_patch", "seal_destiny_hatches" },
                        targetTempMax = 20.0,
                        targetLeakRate = 0.0,
                        passScore = 90
                    }),
                    SortOrder = 5
                }
            }
        };
    }

    // LESSON 06: Habitat Design and Maintenance
    private static Lesson CreateLesson06(Guid moduleId)
    {
        var lessonId = Guid.Parse("55555555-5555-5555-5555-555555555506");
        var labId = Guid.Parse("66666666-6666-6666-6666-666666666606");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 6,
            Title = "Habitat Design and Maintenance",
            Description = "Investigate the architectural engineering of space habitats, including pressure vessel structural alloys, Whipple debris bumpers, cosmic radiation shielding, human factors zoning, and preventative maintenance audits.",
            Content = "Explore modular pressurized cylinders, Whipple shield physics, radiation storm shelters, ergonomic volume allocation, airlock design, and flight hardware inspection checklists.",
            EstimatedDurationMinutes = 45,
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
                    Content = @"### Overview
A space habitat is a pressurized structural sanctuary suspended in a lethal environment of vacuum, hypervelocity orbital debris, and ionizing radiation. Architectural layout, structural material selection, and rigorous preventative maintenance schedules dictate mission survivability and crew mental health.

#### Learning Objectives:
- Analyze structural material trade-offs for space habitats (Aluminum-Lithium 2195 vs carbon-composites vs inflatable vectran).
- Explain the hypervelocity impact mechanics of Whipple micrometeoroid shields.
- Differentiate Galactic Cosmic Rays (GCR) from Solar Particle Events (SPE) and design radiation shelters.
- Understand human factors zoning (private crew quarters, laboratory, galley, hygiene, airlocks).
- Execute systematic habitat inspection protocols and preventative maintenance cycles."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Structural Hull & Whipple Shielding",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Pressure Vessel Engineering
Habitat pressure hulls are generally cylindrical or spherical to minimize bending stress under internal atmospheric pressure ($101.3\text{ kPa}$).
- **Material Selection:** Modern modules utilize **Aluminum-Lithium alloys (Al-Li 2195)**, offering high strength-to-weight ratios, excellent fracture toughness, and superior weldability.

#### The Whipple Bumper Principle
Hypervelocity micrometeoroids and space debris travel at relative velocities between **$7\text{ and }15\text{ km/s}$ ($15,000\text{ to }33,000\text{ mph}$)**. A single solid metal hull would be penetrated easily.

```
Whipple Bumper Standoff Architecture:
  Impact Particle (10 km/s) ----> [ Outer Bumper: 1.5 mm Aluminum ]
                                              |
                                              v (Shock vaporization into plasma/debris cloud)
                                  [ Intermediate Standoff: Nextel / Kevlar ]
                                              |
                                              v (Momentum dispersed over wide area)
                                  [ Inner Pressure Wall: 4.8 mm Al-Li ]
```
The sacrificial outer bumper vaporizes the projectile upon impact, dispersing kinetic energy into an expanding shock cloud that the inner pressure hull safely absorbs."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Space Radiation Protection & Storm Shelters",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Ionizing Radiation Hazards
Beyond Earth's protective magnetosphere (Van Allen belts), two radiation sources threaten astronauts:
1. **Solar Particle Events (SPE):** High-energy proton bursts ejected during solar coronal mass ejections; highly localized in time but acutely lethal if unshielded.
2. **Galactic Cosmic Rays (GCR):** Relativistic atomic nuclei (HZE ions) originating from outside the solar system; low dose rate but highly penetrating and damaging to DNA.

#### Low-Z Material Shielding:
Heavy elements like lead are poor shields in space because heavy ions colliding with heavy nuclei produce dangerous **secondary bremsstrahlung radiation and neutron spallation**.
- **Hydrogen-Rich Materials:** Polyethylene ($C_2H_4$), water storage walls, and dense food provisions absorb radiation with minimal secondary fragmentation.
- **Storm Shelters:** Habitats incorporate an interior central core flanked by water recovery tanks and polyethylene panels where the crew retreats during solar storm alerts."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Ergonomics, Functional Zoning & Maintenance Cycles",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### Human Factors & Habitability Architecture
NASA standard **NASA-STD-3001** defines minimum habitable volumes:
- **Net Habitable Volume (NHV):** Minimum $25\text{ m}^3$ per crew member for missions exceeding 6 months.
- **Private Crew Quarters (CQ):** Acoustic isolation below 48 dBA, individual ventilation ducting, and visual privacy essential for psychological well-being.
- **Airlock Design:** Dual-chamber (Equipment Lock and Crew Lock) to minimize nitrogen gas loss during suit depressurization.

#### Preventative Maintenance Routines:
- **Daily:** Water conductivity sampling, acoustic leak checks.
- **Weekly:** Air filter vacuuming, IMV lint screen de-clogging, microbial contact slides.
- **Monthly:** Hatch silicone gasket greasing (Braycote 601EF), fire extinguisher pressure verification."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **Whipple Shield:** Multi-layer spaced debris armor that shatters incoming hypervelocity projectiles into dispersed fragments.
- **GCR / SPE:** Galactic Cosmic Rays / Solar Particle Events.
- **Bremsstrahlung:** Secondary penetrating X-ray radiation generated when charged particles decelerate in heavy atomic nuclei.
- **Net Habitable Volume (NHV):** Undisturbed interior volume available for crew living and working.

### Scientific Citations & References
- NASA Technical Standard: *NASA-STD-3001: Space Flight Human-System Standard* ([NASA Standards](https://standards.nasa.gov/))
- NASA White Paper: *Micrometeoroid and Orbital Debris (MMOD) Shielding Design Principles* (NASA TP-2009-214785)"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "How does a Whipple shield protect a spacecraft from hypervelocity micrometeoroids traveling at 10 km/s?",
                    Options = JsonSerializer.Serialize(new[] {
                        "It deflects the particle using powerful superconducting magnets",
                        "The outer sacrificial sheet shock-vaporizes the solid projectile into an expanding cloud of fragments, dissipating its momentum before reaching the inner hull",
                        "It catches the particle like a baseball glove using dense lead foam",
                        "It shoots laser pulses to destroy the debris before it arrives"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "The thin outer bumper causes the projectile to shatter and vaporize on impact. The expanding debris cloud disperses kinetic energy across a wide area of the inner pressure wall.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why are hydrogen-rich materials like polyethylene and water tanks preferred over lead for spacecraft radiation shielding?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Lead is transparent to ultraviolet rays",
                        "Collisions between heavy cosmic ray ions and high-density lead nuclei produce dangerous secondary radiation (bremsstrahlung and neutrons)",
                        "Lead evaporates instantly in a vacuum",
                        "Water and polyethylene generate electricity when struck by solar protons"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Heavy metals like lead produce dangerous secondary radiation showers (bremsstrahlung) when struck by high-energy cosmic ions. Low atomic mass hydrogen atoms absorb kinetic energy cleanly without secondary fragmentation.",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "What maintenance procedure is performed on spacecraft pressure hatches to guarantee an airtight vacuum seal?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Painting the hatch with enamel varnish every month",
                        "Inspecting silicone rubber gaskets for micro-tears and lubricating them with low-outgassing perfluorinated grease",
                        "Welding the hatch permanently shut after each EVA",
                        "Pressurizing the hatch seal with liquid nitrogen"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Astronauts inspect hatch elastomeric O-rings for dust particles and gouges, applying space-rated low-outgassing fluorinated lubricants (such as Braycote) to preserve airtight flexibility.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = labId,
                    LessonId = lessonId,
                    ExerciseNumber = 6,
                    Title = "LAB 06 – Habitat Inspection",
                    Scenario = "Conduct a 3D habitat safety audit: Step inside the modular space habitat. Telemetry logs report abnormal airflow velocity in the central node and a degraded acoustic profile. You must walk through the sleeping quarters, laboratory, life support room, airlock, and control deck to identify damaged components, blocked air intakes, and hatch seal anomalies.",
                    LearningObjective = "Navigate the 3D space habitat, conduct systematic hardware inspections, locate missing or compromised life-support components, and complete a maintenance checklist.",
                    InitialConditions = JsonSerializer.Serialize(new
                    {
                        habitatStatus = "Scheduled Maintenance Cycle",
                        inspectedRooms = 0,
                        totalRooms = 8,
                        detectedAnomalies = new[] { "Node 2 IMV filter lint clogging", "Airlock hatch seal foreign debris", "Life Support Room coolant valve seepage" },
                        checklistCompleted = false
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[]
                    {
                        new { id = "clean_imv_screens", label = "Vacuum Clogged IMV Air Grilles in Node 2", impact = "Restores cabin airflow velocity to nominal 0.15 m/s" },
                        new { id = "inspect_airlock_gasket", label = "Wipe and Regrease Airlock Hatch Gasket", impact = "Clears particulate debris and preserves airtight seal" },
                        new { id = "torque_coolant_flange", label = "Tighten Flange on Life Support Coolant Loop B", impact = "Stops micro-seepage and stabilizes line pressure" },
                        new { id = "replace_smoke_detector", label = "Run Self-Test on Laboratory Optical Smoke Sensors", impact = "Verifies fire suppression readiness" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new
                    {
                        recommendedSequence = new[] { "clean_imv_screens", "inspect_airlock_gasket", "torque_coolant_flange" },
                        minAnomaliesFound = 3,
                        passScore = 90
                    }),
                    SortOrder = 6
                }
            }
        };
    }

    // LESSON 07: Electrical Power and Battery Systems
    private static Lesson CreateLesson07(Guid moduleId)
    {
        var lessonId = Guid.Parse("55555555-5555-5555-5555-555555555507");
        var labId = Guid.Parse("66666666-6666-6666-6666-666666666607");

        return new Lesson
        {
            LessonId = lessonId,
            TrainingModuleId = moduleId,
            LessonNumber = 7,
            Title = "Electrical Power and Battery Systems",
            Description = "Master spacecraft power generation architectures, triple-junction solar arrays, beta gimbal sun-tracking, lithium-ion battery orbital charge cycles, and emergency load shedding prioritization.",
            Content = "Explore solar constant thermodynamics, photovoltaic efficiency, PCDU regulation, 120V DC distribution, battery depth-of-discharge management, and critical life support load shedding.",
            EstimatedDurationMinutes = 45,
            SortOrder = 7,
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
Every life-support subsystem—electrolysis cell stacks, air scrubbers, water distillation compressors, coolant pumps, and avionics—depends on an uninterrupted supply of electrical power. In Low Earth Orbit (LEO), spacecraft endure **16 orbits per day**, spending approximately **35 minutes of every 90-minute orbit in total darkness** (orbital eclipse).

#### Learning Objectives:
- Calculate solar array power generation using the solar constant ($S_0 \approx 1,361\text{ W/m}^2$) and cell conversion efficiencies.
- Analyze Solar Array Drive Mechanisms (SADM) and beta gimbal sun-tracking.
- Understand Power Conditioning and Distribution Units (PCDU) and high-voltage DC distribution.
- Model Lithium-ion battery charge/discharge behavior and Depth of Discharge (DoD) lifecycle limits.
- Master emergency load shedding hierarchies during power degradation scenarios."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "2. Photovoltaic Generation & Solar Array Tracking",
                    SectionType = "theory",
                    SortOrder = 2,
                    Content = @"### Solar Power Calculations
The total solar irradiance in Earth orbit is approximately $S_0 = 1,361\text{ W/m}^2$. Power produced by a flat solar array is:
$$P = S_0 \times A \times \eta \times \cos(\theta)$$
Where:
- $A$ is array surface area ($m^2$).
- $\eta$ is cell conversion efficiency (modern space-qualified **triple-junction Gallium Arsenide / GaAs** cells achieve $\eta \approx 30\text{ to }32\%$).
- $\theta$ is the sun incidence angle relative to the array normal vector.

#### Solar Array Drive Mechanisms (SADM)
Spacecraft use motorized two-axis gimbals (Alpha and Beta joints on the ISS) that continuously rotate solar wings to maintain $\theta \approx 0^\circ$ ($\cos(0^\circ) = 1.0$), maximizing electrical generation throughout orbital daylight."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "3. Energy Storage: Lithium-Ion Battery Dynamics",
                    SectionType = "deep_dive",
                    SortOrder = 3,
                    Content = @"### Orbital Day / Night Cycles
In Low Earth Orbit (~400 km altitude):
- **Insolation (Sunlight):** ~55 minutes. Solar arrays power all habitat consumers AND recharge batteries.
- **Eclipse (Shadow):** ~35 minutes. Solar arrays produce 0 kW; the entire habitat runs exclusively on stored battery energy.

$$E\text{ (Watt-hours)} = P\text{ (Watts)} \times t\text{ (hours)}$$

#### Depth of Discharge (DoD) & Battery Lifespan
Spacecraft Lithium-ion battery packs are engineered with high capacity to limit the normal cyclic **Depth of Discharge (DoD) to between $30\%\text{ and }35\%$**.
- Discharging batteries past $80\%$ DoD significantly accelerates chemical degradation, risking thermal runaway and irreversible cell capacity loss.
- High-voltage distribution buses operate at **$120\text{V DC}$** to reduce current ($I = P / V$), dramatically reducing copper wire mass and $I^2R$ resistive thermal losses."
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "4. Emergency Power Management & Load Shedding",
                    SectionType = "engineering_cases",
                    SortOrder = 4,
                    Content = @"### The Load Shedding Hierarchy
When a solar wing jams or a battery cell string fails, power demand exceeds generation capacity. Automated Power Management and Distribution (PMAD) software executes prioritized load shedding:

```
TIER 1 - CRITICAL LIFE SUPPORT & TELEMETRY (NEVER SHUT DOWN):
  - Cabin pressure monitors & emergency O2 valves
  - Primary ITCS water coolant loop pumps
  - Flight computer voting logic & S-band comms

TIER 2 - ESSENTIAL LIFE SUPPORT (PRESERVE AS LONG AS POSSIBLE):
  - Oxygen Generation Assembly (OGA)
  - Carbon Dioxide Removal Assembly (CDRA)
  - Cabin ventilation fans

TIER 3 - NON-ESSENTIAL HABITAT CONSUMERS (FIRST TO SHED):
  - Scientific experiment payload racks
  - Exercise equipment consoles
  - Galley food warmers & non-critical interior lighting
```"
                },
                new()
                {
                    LessonSectionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    Title = "5. Key Terminology & Takeaways",
                    SectionType = "key_takeaway",
                    SortOrder = 5,
                    Content = @"### Essential Terminology
- **PCDU:** Power Conditioning and Distribution Unit.
- **Triple-Junction GaAs:** High-efficiency photovoltaic cells stacking three semiconductor bandgaps (InGaP/InGaAs/Ge).
- **Depth of Discharge (DoD):** The percentage of battery capacity that has been discharged relative to overall maximum capacity.
- **Load Shedding:** The intentional deactivation of non-critical electrical consumers to prevent total system blackout.

### Scientific Citations & References
- NASA Glenn Research Center: *International Space Station Power System Architecture* ([NASA GRC](https://www.nasa.gov/centers-and-facilities/glenn/))
- IEEE Aerospace Conference Proceedings: *Lithium-Ion Battery Performance in Orbital Spacecraft Applications*"
                }
            },
            QuizQuestions = new List<AssessmentQuestion>
            {
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "Why does the International Space Station and modern exploration spacecraft distribute power internally at 120V DC rather than 28V DC?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Higher voltage reduces electrical current (I = P/V), minimizing wire cable weight and I²R resistive heating losses",
                        "120V DC eliminates the need for battery storage",
                        "28V DC cannot power electric motors in microgravity",
                        "Solar cells cannot produce voltages lower than 100V"
                    }),
                    CorrectAnswer = 0,
                    Explanation = "Because power equals voltage times current (P = V * I), raising voltage from 28V to 120V decreases current by more than 4 times. This lowers resistive heat dissipation (I²R) and allows much thinner, lighter copper wiring harnesses.",
                    SortOrder = 1
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "If a habitat consumer draws 15 Amps of current from a 120 Volt DC power bus for 4 hours, how much total energy is consumed?",
                    Options = JsonSerializer.Serialize(new[] { "1,800 Wh (1.8 kWh)", "3,600 Wh (3.6 kWh)", "7,200 Wh (7.2 kWh)", "14,400 Wh (14.4 kWh)" }),
                    CorrectAnswer = 2,
                    Explanation = "Power = V * I = 120 V * 15 A = 1,800 Watts. Energy = Power * Time = 1,800 W * 4 hours = 7,200 Watt-hours (7.2 kWh).",
                    SortOrder = 2
                },
                new()
                {
                    AssessmentQuestionId = Guid.NewGuid(),
                    LessonId = lessonId,
                    QuestionText = "During an electrical power emergency where battery capacity drops near critical levels, which equipment must be shed first?",
                    Options = JsonSerializer.Serialize(new[] {
                        "Primary cabin pressure sensors and ITCS coolant pumps",
                        "Non-essential scientific payload racks and galley food warmers",
                        "Flight computer guidance avionics",
                        "Command-and-control radio communications"
                    }),
                    CorrectAnswer = 1,
                    Explanation = "Non-essential loads like science experiment racks and galley appliances are shed first to preserve critical life support pumps, pressure monitors, and flight computers.",
                    SortOrder = 3
                }
            },
            PracticalExercises = new List<PracticalExercise>
            {
                new()
                {
                    PracticalExerciseId = labId,
                    LessonId = lessonId,
                    ExerciseNumber = 7,
                    Title = "LAB 07 – Power Management Challenge",
                    Scenario = "Power balance alert: Solar Array Wing 2B drive motor has seized, locking the array at a 50° off-sun angle. Photovoltaic power output has dropped from 22 kW to 11.5 kW. The habitat is about to enter a 36-minute orbital eclipse with battery State of Charge (SoC) at 68% and dropping rapidly. Total current demand is 16.8 kW (net deficit of 5.3 kW in daylight and 16.8 kW in eclipse).",
                    LearningObjective = "Monitor the live power balance dashboard, shed non-essential electrical consumers, manage battery Depth of Discharge (DoD), and prevent life-support blackout.",
                    InitialConditions = JsonSerializer.Serialize(new
                    {
                        solarGenerationKw = 11.5,
                        currentDemandKw = 16.8,
                        netPowerDeficitKw = -5.3,
                        batterySocPct = 68.0,
                        eclipseMinutesRemaining = 36,
                        sheddableLoadsKw = new
                        {
                            scienceRacks = 4.2,
                            galleyWarmers = 1.8,
                            exerciseEquipment = 0.8,
                            interiorSecondaryLights = 0.6
                        }
                    }),
                    AvailableActions = JsonSerializer.Serialize(new[]
                    {
                        new { id = "shed_science_payloads", label = "Shed Science Experiment Payload Racks", impact = "Cuts demand by 4.2 kW; protects scientific data buffer" },
                        new { id = "shed_galley_exercise", label = "Deactivate Galley Warmers & Exercise Consoles", impact = "Cuts demand by 2.6 kW" },
                        new { id = "dim_secondary_lighting", label = "Switch Habitat Lighting to Low-Power Night Mode", impact = "Cuts demand by 0.6 kW" },
                        new { id = "shut_down_itcs_pumps", label = "Shut Down Primary ITCS Water Pumps", impact = "Causes avionics overheating within 15 minutes (FORBIDDEN)" }
                    }),
                    EvaluationCriteria = JsonSerializer.Serialize(new
                    {
                        recommendedSequence = new[] { "shed_science_payloads", "shed_galley_exercise", "dim_secondary_lighting" },
                        targetDemandMax = 10.0,
                        minBatterySoc = 50.0,
                        passScore = 90
                    }),
                    SortOrder = 7
                }
            }
        };
    }
}

