namespace AstroBase.API.DTOs;

public class CourseDto
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; }
    public int ModuleCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class TrainingModuleDto
{
    public Guid TrainingModuleId { get; set; }
    public Guid CourseId { get; set; }
    public int ModuleNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; }
    public int LessonCount { get; set; }
    public int CompletedLessonsCount { get; set; }
    public double ProgressPercentage { get; set; }
    public bool IsAvailable { get; set; }
}

public class LessonSummaryDto
{
    public Guid LessonId { get; set; }
    public Guid TrainingModuleId { get; set; }
    public int LessonNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; }
    public int SortOrder { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? LastAccessedAt { get; set; }
    public bool HasQuizAttempt { get; set; }
    public int? BestScore { get; set; }
    public int? TotalQuestions { get; set; }
}

public class LessonSectionDto
{
    public Guid LessonSectionId { get; set; }
    public Guid LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string SectionType { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public class LessonDetailDto
{
    public Guid LessonId { get; set; }
    public Guid TrainingModuleId { get; set; }
    public int LessonNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; }
    public int SortOrder { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? LastAccessedAt { get; set; }
    public List<LessonSectionDto> Sections { get; set; } = new();
    public int QuestionCount { get; set; }
    public bool HasQuizAttempt { get; set; }
    public int? BestScore { get; set; }
    public PracticalExerciseDto? PracticalExercise { get; set; }
}

public class AssessmentQuestionDto
{
    public Guid AssessmentQuestionId { get; set; }
    public Guid LessonId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public int SortOrder { get; set; }
}

public class SubmitQuizRequestDto
{
    public Dictionary<Guid, int> Answers { get; set; } = new();
}

public class QuestionFeedbackDto
{
    public Guid AssessmentQuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public int SelectedOptionIndex { get; set; }
    public int CorrectOptionIndex { get; set; }
    public bool IsCorrect { get; set; }
    public string Explanation { get; set; } = string.Empty;
}

public class SubmitQuizResponseDto
{
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public double Percentage { get; set; }
    public bool Passed { get; set; }
    public bool LessonCompleted { get; set; }
    public List<QuestionFeedbackDto> Feedback { get; set; } = new();
}

public class LearnerProgressDto
{
    public Guid LearnerId { get; set; }
    public int TotalModules { get; set; } = 8;
    public int CompletedModules { get; set; }
    public int TotalLessons { get; set; }
    public int CompletedLessons { get; set; }
    public double OverallProgressPercent { get; set; }
    public string CurrentTrainingLevel { get; set; } = "Beginner / Foundation";
    public string ActiveModuleTitle { get; set; } = "ASTRONAUT FUNDAMENTALS";
    public double ActiveModuleProgressPercent { get; set; }
    public int TotalEstimatedMinutes { get; set; }
    public int CompletedMinutes { get; set; }
}

public class LearnerActivityDto
{
    public Guid ActivityId { get; set; }
    public string ActivityType { get; set; } = string.Empty; // "LessonCompleted", "QuizAttempt", "LessonStarted", "PracticalExerciseCompleted"
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public int? Score { get; set; }
    public int? TotalQuestions { get; set; }
}

public class PracticalExerciseDto
{
    public Guid PracticalExerciseId { get; set; }
    public Guid LessonId { get; set; }
    public int ExerciseNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Scenario { get; set; } = string.Empty;
    public string LearningObjective { get; set; } = string.Empty;
    public string InitialConditions { get; set; } = "{}";
    public string AvailableActions { get; set; } = "[]";
    public string EvaluationCriteria { get; set; } = "{}";
    public int SortOrder { get; set; }
    public bool HasAttempt { get; set; }
    public int? BestScore { get; set; }
    public bool IsPassed { get; set; }
}

public class SubmitExerciseRequestDto
{
    public string ActionHistory { get; set; } = "[]";
    public Dictionary<string, string> Decisions { get; set; } = new();
}

public class SubmitExerciseResponseDto
{
    public int Score { get; set; }
    public bool IsPassed { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public string SystemOutcome { get; set; } = string.Empty;
    public string Debriefing { get; set; } = string.Empty;
}


