namespace AstroBase.API.Models;

public class AssessmentAttempt
{
    public Guid AssessmentAttemptId { get; set; } = Guid.NewGuid();
    public Guid LearnerId { get; set; }
    public Guid LessonId { get; set; }
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;

    public Lesson? Lesson { get; set; }
}

