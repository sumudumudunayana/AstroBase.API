namespace AstroBase.API.Models;

public class PracticalExerciseAttempt
{
    public Guid PracticalExerciseAttemptId { get; set; } = Guid.NewGuid();
    public Guid LearnerId { get; set; }
    public Guid PracticalExerciseId { get; set; }
    public int Score { get; set; }
    public bool IsPassed { get; set; }
    public string ActionHistory { get; set; } = "[]"; // JSON record of student decisions
    public string Feedback { get; set; } = string.Empty;
    public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;

    public PracticalExercise? PracticalExercise { get; set; }
}

