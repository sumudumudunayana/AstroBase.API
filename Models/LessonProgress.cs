namespace AstroBase.API.Models;

public class LessonProgress
{
    public Guid LessonProgressId { get; set; } = Guid.NewGuid();
    public Guid LearnerId { get; set; }
    public Guid LessonId { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;

    public Lesson? Lesson { get; set; }
}

