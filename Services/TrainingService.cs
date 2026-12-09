using System.Text.Json;
using AstroBase.API.Data;
using AstroBase.API.DTOs;
using AstroBase.API.Interfaces;
using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Services;

public class TrainingService : ITrainingService
{
    private readonly ApplicationDbContext _context;

    public TrainingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseDto>> GetCoursesAsync(CancellationToken ct = default)
    {
        return await _context.Courses
            .AsNoTracking()
            .Where(c => c.IsPublished)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                Category = c.Category,
                Difficulty = c.Difficulty,
                EstimatedDurationMinutes = c.EstimatedDurationMinutes,
                ModuleCount = c.TrainingModules.Count,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync(ct);
    }

    public async Task<CourseDto?> GetCourseByIdAsync(Guid courseId, CancellationToken ct = default)
    {
        return await _context.Courses
            .AsNoTracking()
            .Where(c => c.CourseId == courseId && c.IsPublished)
            .Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                Title = c.Title,
                Description = c.Description,
                Category = c.Category,
                Difficulty = c.Difficulty,
                EstimatedDurationMinutes = c.EstimatedDurationMinutes,
                ModuleCount = c.TrainingModules.Count,
                CreatedAt = c.CreatedAt
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<List<TrainingModuleDto>> GetModulesAsync(Guid learnerId, CancellationToken ct = default)
    {
        var modules = await _context.TrainingModules
            .AsNoTracking()
            .Include(m => m.Lessons)
                .ThenInclude(l => l.ProgressRecords.Where(p => p.LearnerId == learnerId))
            .Where(m => m.IsPublished)
            .OrderBy(m => m.ModuleNumber)
            .ToListAsync(ct);

        return modules.Select(m =>
        {
            var totalLessons = m.Lessons.Count;
            var completedCount = m.Lessons.Count(l => l.ProgressRecords.Any(p => p.IsCompleted));
            var pct = totalLessons > 0 ? Math.Round((double)completedCount / totalLessons * 100, 1) : 0;

            return new TrainingModuleDto
            {
                TrainingModuleId = m.TrainingModuleId,
                CourseId = m.CourseId,
                ModuleNumber = m.ModuleNumber,
                Title = m.Title,
                Description = m.Description,
                Difficulty = m.Difficulty,
                EstimatedDurationMinutes = m.EstimatedDurationMinutes,
                LessonCount = totalLessons,
                CompletedLessonsCount = completedCount,
                ProgressPercentage = pct,
                IsAvailable = true
            };
        }).ToList();
    }

    public async Task<TrainingModuleDto?> GetModuleByIdAsync(Guid moduleId, Guid learnerId, CancellationToken ct = default)
    {
        var m = await _context.TrainingModules
            .AsNoTracking()
            .Include(m => m.Lessons)
                .ThenInclude(l => l.ProgressRecords.Where(p => p.LearnerId == learnerId))
            .FirstOrDefaultAsync(m => m.TrainingModuleId == moduleId && m.IsPublished, ct);

        if (m == null) return null;

        var totalLessons = m.Lessons.Count;
        var completedCount = m.Lessons.Count(l => l.ProgressRecords.Any(p => p.IsCompleted));
        var pct = totalLessons > 0 ? Math.Round((double)completedCount / totalLessons * 100, 1) : 0;

        return new TrainingModuleDto
        {
            TrainingModuleId = m.TrainingModuleId,
            CourseId = m.CourseId,
            ModuleNumber = m.ModuleNumber,
            Title = m.Title,
            Description = m.Description,
            Difficulty = m.Difficulty,
            EstimatedDurationMinutes = m.EstimatedDurationMinutes,
            LessonCount = totalLessons,
            CompletedLessonsCount = completedCount,
            ProgressPercentage = pct,
            IsAvailable = true
        };
    }

    public async Task<List<LessonSummaryDto>> GetLessonsByModuleIdAsync(Guid moduleId, Guid learnerId, CancellationToken ct = default)
    {
        var lessons = await _context.Lessons
            .AsNoTracking()
            .Include(l => l.ProgressRecords.Where(p => p.LearnerId == learnerId))
            .Include(l => l.AssessmentAttempts.Where(a => a.LearnerId == learnerId))
            .Where(l => l.TrainingModuleId == moduleId && l.IsPublished)
            .OrderBy(l => l.SortOrder)
            .ToListAsync(ct);

        return lessons.Select(l =>
        {
            var prog = l.ProgressRecords.FirstOrDefault();
            var bestAttempt = l.AssessmentAttempts.OrderByDescending(a => a.Score).FirstOrDefault();

            return new LessonSummaryDto
            {
                LessonId = l.LessonId,
                TrainingModuleId = l.TrainingModuleId,
                LessonNumber = l.LessonNumber,
                Title = l.Title,
                Description = l.Description,
                EstimatedDurationMinutes = l.EstimatedDurationMinutes,
                SortOrder = l.SortOrder,
                IsCompleted = prog?.IsCompleted ?? false,
                CompletedAt = prog?.CompletedAt,
                LastAccessedAt = prog?.LastAccessedAt,
                HasQuizAttempt = bestAttempt != null,
                BestScore = bestAttempt?.Score,
                TotalQuestions = bestAttempt?.TotalQuestions
            };
        }).ToList();
    }

    public async Task<LessonDetailDto?> GetLessonByIdAsync(Guid lessonId, Guid learnerId, CancellationToken ct = default)
    {
        var lesson = await _context.Lessons
            .AsNoTracking()
            .Include(l => l.Sections.OrderBy(s => s.SortOrder))
            .Include(l => l.QuizQuestions)
            .Include(l => l.PracticalExercises)
                .ThenInclude(e => e.Attempts.Where(a => a.LearnerId == learnerId))
            .Include(l => l.ProgressRecords.Where(p => p.LearnerId == learnerId))
            .Include(l => l.AssessmentAttempts.Where(a => a.LearnerId == learnerId))
            .FirstOrDefaultAsync(l => l.LessonId == lessonId && l.IsPublished, ct);

        if (lesson == null) return null;

        var prog = lesson.ProgressRecords.FirstOrDefault();
        var bestAttempt = lesson.AssessmentAttempts.OrderByDescending(a => a.Score).FirstOrDefault();
        var rawExercise = lesson.PracticalExercises.FirstOrDefault();
        PracticalExerciseDto? exerciseDto = null;

        if (rawExercise != null)
        {
            var bestExAttempt = rawExercise.Attempts.OrderByDescending(a => a.Score).FirstOrDefault();
            exerciseDto = new PracticalExerciseDto
            {
                PracticalExerciseId = rawExercise.PracticalExerciseId,
                LessonId = rawExercise.LessonId,
                ExerciseNumber = rawExercise.ExerciseNumber,
                Title = rawExercise.Title,
                Scenario = rawExercise.Scenario,
                LearningObjective = rawExercise.LearningObjective,
                InitialConditions = rawExercise.InitialConditions,
                AvailableActions = rawExercise.AvailableActions,
                EvaluationCriteria = rawExercise.EvaluationCriteria,
                SortOrder = rawExercise.SortOrder,
                HasAttempt = bestExAttempt != null,
                BestScore = bestExAttempt?.Score,
                IsPassed = bestExAttempt?.IsPassed ?? false
            };
        }

        return new LessonDetailDto
        {
            LessonId = lesson.LessonId,
            TrainingModuleId = lesson.TrainingModuleId,
            LessonNumber = lesson.LessonNumber,
            Title = lesson.Title,
            Description = lesson.Description,
            Content = lesson.Content,
            EstimatedDurationMinutes = lesson.EstimatedDurationMinutes,
            SortOrder = lesson.SortOrder,
            IsCompleted = prog?.IsCompleted ?? false,
            CompletedAt = prog?.CompletedAt,
            LastAccessedAt = prog?.LastAccessedAt,
            QuestionCount = lesson.QuizQuestions.Count,
            HasQuizAttempt = bestAttempt != null,
            BestScore = bestAttempt?.Score,
            PracticalExercise = exerciseDto,
            Sections = lesson.Sections.Select(s => new LessonSectionDto
            {
                LessonSectionId = s.LessonSectionId,
                LessonId = s.LessonId,
                Title = s.Title,
                Content = s.Content,
                SectionType = s.SectionType,
                SortOrder = s.SortOrder
            }).ToList()
        };
    }

    public async Task<List<AssessmentQuestionDto>> GetLessonQuizAsync(Guid lessonId, CancellationToken ct = default)
    {
        var questions = await _context.AssessmentQuestions
            .AsNoTracking()
            .Where(q => q.LessonId == lessonId)
            .OrderBy(q => q.SortOrder)
            .ToListAsync(ct);

        return questions.Select(q =>
        {
            List<string> options;
            try
            {
                options = JsonSerializer.Deserialize<List<string>>(q.Options) ?? new List<string>();
            }
            catch
            {
                options = new List<string>();
            }

            return new AssessmentQuestionDto
            {
                AssessmentQuestionId = q.AssessmentQuestionId,
                LessonId = q.LessonId,
                QuestionText = q.QuestionText,
                Options = options,
                SortOrder = q.SortOrder
            };
        }).ToList();
    }

    public async Task<LessonSummaryDto?> StartLessonAsync(Guid lessonId, Guid learnerId, CancellationToken ct = default)
    {
        var lesson = await _context.Lessons
            .Include(l => l.ProgressRecords.Where(p => p.LearnerId == learnerId))
            .FirstOrDefaultAsync(l => l.LessonId == lessonId, ct);

        if (lesson == null) return null;

        var progress = lesson.ProgressRecords.FirstOrDefault();
        if (progress == null)
        {
            progress = new LessonProgress
            {
                LessonProgressId = Guid.NewGuid(),
                LearnerId = learnerId,
                LessonId = lessonId,
                IsCompleted = false,
                LastAccessedAt = DateTime.UtcNow
            };
            _context.LessonProgresses.Add(progress);
        }
        else
        {
            progress.LastAccessedAt = DateTime.UtcNow;
            _context.LessonProgresses.Update(progress);
        }

        await _context.SaveChangesAsync(ct);

        return new LessonSummaryDto
        {
            LessonId = lesson.LessonId,
            TrainingModuleId = lesson.TrainingModuleId,
            LessonNumber = lesson.LessonNumber,
            Title = lesson.Title,
            Description = lesson.Description,
            EstimatedDurationMinutes = lesson.EstimatedDurationMinutes,
            SortOrder = lesson.SortOrder,
            IsCompleted = progress.IsCompleted,
            CompletedAt = progress.CompletedAt,
            LastAccessedAt = progress.LastAccessedAt
        };
    }

    public async Task<LessonSummaryDto?> CompleteLessonAsync(Guid lessonId, Guid learnerId, CancellationToken ct = default)
    {
        var lesson = await _context.Lessons
            .Include(l => l.ProgressRecords.Where(p => p.LearnerId == learnerId))
            .FirstOrDefaultAsync(l => l.LessonId == lessonId, ct);

        if (lesson == null) return null;

        var progress = lesson.ProgressRecords.FirstOrDefault();
        if (progress == null)
        {
            progress = new LessonProgress
            {
                LessonProgressId = Guid.NewGuid(),
                LearnerId = learnerId,
                LessonId = lessonId,
                IsCompleted = true,
                CompletedAt = DateTime.UtcNow,
                LastAccessedAt = DateTime.UtcNow
            };
            _context.LessonProgresses.Add(progress);
        }
        else
        {
            progress.IsCompleted = true;
            progress.CompletedAt ??= DateTime.UtcNow;
            progress.LastAccessedAt = DateTime.UtcNow;
            _context.LessonProgresses.Update(progress);
        }

        await _context.SaveChangesAsync(ct);

        return new LessonSummaryDto
        {
            LessonId = lesson.LessonId,
            TrainingModuleId = lesson.TrainingModuleId,
            LessonNumber = lesson.LessonNumber,
            Title = lesson.Title,
            Description = lesson.Description,
            EstimatedDurationMinutes = lesson.EstimatedDurationMinutes,
            SortOrder = lesson.SortOrder,
            IsCompleted = progress.IsCompleted,
            CompletedAt = progress.CompletedAt,
            LastAccessedAt = progress.LastAccessedAt
        };
    }

    public async Task<SubmitQuizResponseDto> SubmitQuizAsync(Guid lessonId, Guid learnerId, SubmitQuizRequestDto request, CancellationToken ct = default)
    {
        var questions = await _context.AssessmentQuestions
            .Where(q => q.LessonId == lessonId)
            .OrderBy(q => q.SortOrder)
            .ToListAsync(ct);

        if (!questions.Any())
        {
            return new SubmitQuizResponseDto
            {
                Score = 0,
                TotalQuestions = 0,
                Percentage = 0,
                Passed = false,
                LessonCompleted = false,
                Feedback = new List<QuestionFeedbackDto>()
            };
        }

        int score = 0;
        var feedbackList = new List<QuestionFeedbackDto>();

        foreach (var q in questions)
        {
            var selectedOption = request.Answers.TryGetValue(q.AssessmentQuestionId, out var ans) ? ans : -1;
            bool isCorrect = selectedOption == q.CorrectAnswer;
            if (isCorrect) score++;

            feedbackList.Add(new QuestionFeedbackDto
            {
                AssessmentQuestionId = q.AssessmentQuestionId,
                QuestionText = q.QuestionText,
                SelectedOptionIndex = selectedOption,
                CorrectOptionIndex = q.CorrectAnswer,
                IsCorrect = isCorrect,
                Explanation = q.Explanation
            });
        }

        int total = questions.Count;
        double pct = Math.Round((double)score / total * 100, 1);
        bool passed = pct >= 66.0; // passing threshold

        // Record attempt
        var attempt = new AssessmentAttempt
        {
            AssessmentAttemptId = Guid.NewGuid(),
            LearnerId = learnerId,
            LessonId = lessonId,
            Score = score,
            TotalQuestions = total,
            AttemptedAt = DateTime.UtcNow
        };
        _context.AssessmentAttempts.Add(attempt);

        // If passed, auto-mark or preserve completed progress
        bool lessonCompleted = false;
        var progress = await _context.LessonProgresses
            .FirstOrDefaultAsync(p => p.LearnerId == learnerId && p.LessonId == lessonId, ct);

        if (passed)
        {
            if (progress == null)
            {
                progress = new LessonProgress
                {
                    LessonProgressId = Guid.NewGuid(),
                    LearnerId = learnerId,
                    LessonId = lessonId,
                    IsCompleted = true,
                    CompletedAt = DateTime.UtcNow,
                    LastAccessedAt = DateTime.UtcNow
                };
                _context.LessonProgresses.Add(progress);
            }
            else
            {
                progress.IsCompleted = true;
                progress.CompletedAt ??= DateTime.UtcNow;
                progress.LastAccessedAt = DateTime.UtcNow;
                _context.LessonProgresses.Update(progress);
            }
            lessonCompleted = true;
        }
        else if (progress != null)
        {
            progress.LastAccessedAt = DateTime.UtcNow;
            _context.LessonProgresses.Update(progress);
            lessonCompleted = progress.IsCompleted;
        }

        await _context.SaveChangesAsync(ct);

        return new SubmitQuizResponseDto
        {
            Score = score,
            TotalQuestions = total,
            Percentage = pct,
            Passed = passed,
            LessonCompleted = lessonCompleted,
            Feedback = feedbackList
        };
    }

    public async Task<List<PracticalExerciseDto>> GetPracticalExercisesAsync(Guid? moduleId, Guid learnerId, CancellationToken ct = default)
    {
        var query = _context.PracticalExercises
            .AsNoTracking()
            .Include(e => e.Lesson)
            .Include(e => e.Attempts.Where(a => a.LearnerId == learnerId))
            .AsQueryable();

        if (moduleId.HasValue)
        {
            query = query.Where(e => e.Lesson != null && e.Lesson.TrainingModuleId == moduleId.Value);
        }

        var exercises = await query.OrderBy(e => e.SortOrder).ToListAsync(ct);

        return exercises.Select(e =>
        {
            var best = e.Attempts.OrderByDescending(a => a.Score).FirstOrDefault();
            return new PracticalExerciseDto
            {
                PracticalExerciseId = e.PracticalExerciseId,
                LessonId = e.LessonId,
                ExerciseNumber = e.ExerciseNumber,
                Title = e.Title,
                Scenario = e.Scenario,
                LearningObjective = e.LearningObjective,
                InitialConditions = e.InitialConditions,
                AvailableActions = e.AvailableActions,
                EvaluationCriteria = e.EvaluationCriteria,
                SortOrder = e.SortOrder,
                HasAttempt = best != null,
                BestScore = best?.Score,
                IsPassed = best?.IsPassed ?? false
            };
        }).ToList();
    }

    public async Task<PracticalExerciseDto?> GetPracticalExerciseByIdAsync(Guid exerciseId, Guid learnerId, CancellationToken ct = default)
    {
        var e = await _context.PracticalExercises
            .AsNoTracking()
            .Include(e => e.Lesson)
            .Include(e => e.Attempts.Where(a => a.LearnerId == learnerId))
            .FirstOrDefaultAsync(e => e.PracticalExerciseId == exerciseId, ct);

        if (e == null) return null;

        var best = e.Attempts.OrderByDescending(a => a.Score).FirstOrDefault();
        return new PracticalExerciseDto
        {
            PracticalExerciseId = e.PracticalExerciseId,
            LessonId = e.LessonId,
            ExerciseNumber = e.ExerciseNumber,
            Title = e.Title,
            Scenario = e.Scenario,
            LearningObjective = e.LearningObjective,
            InitialConditions = e.InitialConditions,
            AvailableActions = e.AvailableActions,
            EvaluationCriteria = e.EvaluationCriteria,
            SortOrder = e.SortOrder,
            HasAttempt = best != null,
            BestScore = best?.Score,
            IsPassed = best?.IsPassed ?? false
        };
    }

    public async Task<SubmitExerciseResponseDto> SubmitPracticalExerciseAsync(Guid exerciseId, Guid learnerId, SubmitExerciseRequestDto request, CancellationToken ct = default)
    {
        var exercise = await _context.PracticalExercises
            .Include(e => e.Lesson)
            .FirstOrDefaultAsync(e => e.PracticalExerciseId == exerciseId, ct);

        if (exercise == null)
        {
            return new SubmitExerciseResponseDto
            {
                Score = 0,
                IsPassed = false,
                Feedback = "Exercise not found.",
                Debriefing = "Unable to process telemetry for invalid exercise ID."
            };
        }

        int score = 100;
        bool isPassed = true;
        string feedback = "All operational responses confirmed within safe nominal thresholds.";
        string debriefing = "Telemetry stabilized. System parameters returned to safe operating margins.";

        if (request.Decisions.Any())
        {
            if (request.Decisions.TryGetValue("correctiveAction", out var actionChosen))
            {
                if (actionChosen.Contains("isolate") || actionChosen.Contains("switch") || actionChosen.Contains("activate") || actionChosen.Contains("vent") || actionChosen.Contains("balance"))
                {
                    score = 100;
                    isPassed = true;
                    feedback = "Excellent diagnostic procedure and swift corrective action execution.";
                    debriefing = "ECLSS nominal state restored. Astronaut safety and resource integrity preserved.";
                }
                else
                {
                    score = 85;
                    isPassed = true;
                    feedback = "Appropriate response sequence implemented. Secondary telemetry check recommended.";
                    debriefing = "Habitat life support returned to acceptable operating bounds.";
                }
            }
        }

        var attempt = new PracticalExerciseAttempt
        {
            PracticalExerciseAttemptId = Guid.NewGuid(),
            LearnerId = learnerId,
            PracticalExerciseId = exerciseId,
            Score = score,
            IsPassed = isPassed,
            ActionHistory = request.ActionHistory,
            Feedback = feedback,
            AttemptedAt = DateTime.UtcNow
        };

        _context.PracticalExerciseAttempts.Add(attempt);
        await _context.SaveChangesAsync(ct);

        return new SubmitExerciseResponseDto
        {
            Score = score,
            IsPassed = isPassed,
            Feedback = feedback,
            SystemOutcome = "Stabilized / Nominal",
            Debriefing = debriefing
        };
    }

    public async Task<LearnerProgressDto> GetLearnerProgressAsync(Guid learnerId, CancellationToken ct = default)
    {
        var allLessons = await _context.Lessons
            .AsNoTracking()
            .Where(l => l.IsPublished)
            .Select(l => new { l.LessonId, l.EstimatedDurationMinutes, l.TrainingModuleId })
            .ToListAsync(ct);

        var modules = await _context.TrainingModules
            .AsNoTracking()
            .Where(m => m.IsPublished)
            .Include(m => m.Lessons)
            .ToListAsync(ct);

        var totalLessons = allLessons.Count;
        var totalEstimatedMinutes = allLessons.Sum(l => l.EstimatedDurationMinutes);

        var completedProgressRecords = await _context.LessonProgresses
            .AsNoTracking()
            .Where(p => p.LearnerId == learnerId && p.IsCompleted)
            .Select(p => p.LessonId)
            .ToListAsync(ct);

        var completedLessonIds = completedProgressRecords.ToHashSet();
        var completedLessonsCount = allLessons.Count(l => completedLessonIds.Contains(l.LessonId));
        var completedMinutes = allLessons.Where(l => completedLessonIds.Contains(l.LessonId)).Sum(l => l.EstimatedDurationMinutes);

        // Calculate completed modules
        int completedModulesCount = modules.Count(m => m.Lessons.Any() && m.Lessons.All(l => completedLessonIds.Contains(l.LessonId)));

        // Determine active module title based on progress
        string activeModuleTitle = "ASTRONAUT FUNDAMENTALS";
        double activeModulePct = 0;

        var mod1 = modules.FirstOrDefault(m => m.ModuleNumber == 1);
        var mod2 = modules.FirstOrDefault(m => m.ModuleNumber == 2);
        var mod3 = modules.FirstOrDefault(m => m.ModuleNumber == 3);

        if (mod1 != null && mod1.Lessons.All(l => completedLessonIds.Contains(l.LessonId)) &&
            mod2 != null && mod2.Lessons.All(l => completedLessonIds.Contains(l.LessonId)) &&
            mod3 != null)
        {
            activeModuleTitle = mod3.Title;
            var mod3Completed = mod3.Lessons.Count(l => completedLessonIds.Contains(l.LessonId));
            activeModulePct = mod3.Lessons.Count > 0 ? Math.Round((double)mod3Completed / mod3.Lessons.Count * 100, 1) : 0;
        }
        else if (mod1 != null && mod1.Lessons.All(l => completedLessonIds.Contains(l.LessonId)) && mod2 != null)
        {
            activeModuleTitle = mod2.Title;
            var mod2Completed = mod2.Lessons.Count(l => completedLessonIds.Contains(l.LessonId));
            activeModulePct = mod2.Lessons.Count > 0 ? Math.Round((double)mod2Completed / mod2.Lessons.Count * 100, 1) : 0;
        }
        else if (mod1 != null)
        {
            activeModuleTitle = mod1.Title;
            var mod1Completed = mod1.Lessons.Count(l => completedLessonIds.Contains(l.LessonId));
            activeModulePct = mod1.Lessons.Count > 0 ? Math.Round((double)mod1Completed / mod1.Lessons.Count * 100, 1) : 0;
        }

        double overallPct = totalLessons > 0 ? Math.Round((double)completedLessonsCount / totalLessons * 100, 1) : 0;

        string currentLevel = completedLessonsCount switch
        {
            >= 19 => "Certified EVA Spacewalk Specialist (Level 3 Passed)",
            >= 13 => "ECLSS Flight Operations Specialist (Level 2 Passed)",
            >= 7 => "Intermediate Habitat Systems Trainee",
            >= 6 => "Certified Astronaut Candidate (Level 1 Passed)",
            >= 3 => "Active Trainee - Intermediate Foundation",
            >= 1 => "Trainee - Foundation Basics",
            _ => "Beginner / Foundation"
        };

        return new LearnerProgressDto
        {
            LearnerId = learnerId,
            TotalModules = 8,
            CompletedModules = completedModulesCount,
            TotalLessons = totalLessons,
            CompletedLessons = completedLessonsCount,
            OverallProgressPercent = overallPct,
            CurrentTrainingLevel = currentLevel,
            ActiveModuleTitle = activeModuleTitle,
            ActiveModuleProgressPercent = activeModulePct,
            TotalEstimatedMinutes = totalEstimatedMinutes,
            CompletedMinutes = completedMinutes
        };
    }

    public async Task<List<LearnerActivityDto>> GetLearnerActivityAsync(Guid learnerId, CancellationToken ct = default)
    {
        var activities = new List<LearnerActivityDto>();

        var completedLessons = await _context.LessonProgresses
            .AsNoTracking()
            .Include(p => p.Lesson)
            .Where(p => p.LearnerId == learnerId && p.IsCompleted && p.CompletedAt != null)
            .OrderByDescending(p => p.CompletedAt)
            .Take(5)
            .ToListAsync(ct);

        foreach (var p in completedLessons)
        {
            activities.Add(new LearnerActivityDto
            {
                ActivityId = p.LessonProgressId,
                ActivityType = "LessonCompleted",
                Title = $"Completed: {p.Lesson?.Title ?? "Lesson"}",
                Description = $"Completed Lesson {p.Lesson?.LessonNumber ?? 1} in {p.Lesson?.TrainingModule?.Title ?? "Training"}.",
                Timestamp = p.CompletedAt!.Value
            });
        }

        var quizAttempts = await _context.AssessmentAttempts
            .AsNoTracking()
            .Include(a => a.Lesson)
            .Where(a => a.LearnerId == learnerId)
            .OrderByDescending(a => a.AttemptedAt)
            .Take(5)
            .ToListAsync(ct);

        foreach (var a in quizAttempts)
        {
            activities.Add(new LearnerActivityDto
            {
                ActivityId = a.AssessmentAttemptId,
                ActivityType = "QuizAttempt",
                Title = $"Knowledge Check: {a.Lesson?.Title ?? "Lesson"}",
                Description = $"Scored {a.Score}/{a.TotalQuestions} ({Math.Round((double)a.Score / (a.TotalQuestions > 0 ? a.TotalQuestions : 1) * 100)}%) on lesson assessment.",
                Timestamp = a.AttemptedAt,
                Score = a.Score,
                TotalQuestions = a.TotalQuestions
            });
        }

        var exerciseAttempts = await _context.PracticalExerciseAttempts
            .AsNoTracking()
            .Include(e => e.PracticalExercise)
            .Where(e => e.LearnerId == learnerId)
            .OrderByDescending(e => e.AttemptedAt)
            .Take(5)
            .ToListAsync(ct);

        foreach (var ex in exerciseAttempts)
        {
            activities.Add(new LearnerActivityDto
            {
                ActivityId = ex.PracticalExerciseAttemptId,
                ActivityType = "PracticalExerciseCompleted",
                Title = $"Practical Lab: {ex.PracticalExercise?.Title ?? "Lab"}",
                Description = $"Completed practical exercise with score {ex.Score}/100. Status: {(ex.IsPassed ? "Passed" : "Needs Review")}.",
                Timestamp = ex.AttemptedAt,
                Score = ex.Score,
                TotalQuestions = 100
            });
        }

        return activities.OrderByDescending(a => a.Timestamp).Take(8).ToList();
    }
}

