using AstroBase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options
    ) : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<TrainingModule> TrainingModules => Set<TrainingModule>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LessonSection> LessonSections => Set<LessonSection>();
    public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();
    public DbSet<AssessmentQuestion> AssessmentQuestions => Set<AssessmentQuestion>();
    public DbSet<AssessmentAttempt> AssessmentAttempts => Set<AssessmentAttempt>();
    public DbSet<PracticalExercise> PracticalExercises => Set<PracticalExercise>();
    public DbSet<PracticalExerciseAttempt> PracticalExerciseAttempts => Set<PracticalExerciseAttempt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Course -> TrainingModule
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(c => c.CourseId);
            entity.Property(c => c.Title).HasMaxLength(200).IsRequired();
            entity.Property(c => c.Category).HasMaxLength(100);
            entity.Property(c => c.Difficulty).HasMaxLength(50);
            entity.HasMany(c => c.TrainingModules)
                  .WithOne(m => m.Course)
                  .HasForeignKey(m => m.CourseId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // TrainingModule -> Lesson
        modelBuilder.Entity<TrainingModule>(entity =>
        {
            entity.HasKey(m => m.TrainingModuleId);
            entity.Property(m => m.Title).HasMaxLength(200).IsRequired();
            entity.Property(m => m.Difficulty).HasMaxLength(50);
            entity.HasMany(m => m.Lessons)
                  .WithOne(l => l.TrainingModule)
                  .HasForeignKey(l => l.TrainingModuleId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Lesson -> LessonSection, AssessmentQuestion, LessonProgress, AssessmentAttempt
        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(l => l.LessonId);
            entity.Property(l => l.Title).HasMaxLength(200).IsRequired();
            entity.HasMany(l => l.Sections)
                  .WithOne(s => s.Lesson)
                  .HasForeignKey(s => s.LessonId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(l => l.QuizQuestions)
                  .WithOne(q => q.Lesson)
                  .HasForeignKey(q => q.LessonId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(l => l.ProgressRecords)
                  .WithOne(p => p.Lesson)
                  .HasForeignKey(p => p.LessonId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(l => l.AssessmentAttempts)
                  .WithOne(a => a.Lesson)
                  .HasForeignKey(a => a.LessonId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(l => l.PracticalExercises)
                  .WithOne(e => e.Lesson)
                  .HasForeignKey(e => e.LessonId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // PracticalExercise configuration
        modelBuilder.Entity<PracticalExercise>(entity =>
        {
            entity.HasKey(e => e.PracticalExerciseId);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.HasMany(e => e.Attempts)
                  .WithOne(a => a.PracticalExercise)
                  .HasForeignKey(a => a.PracticalExerciseId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // PracticalExerciseAttempt index on LearnerId + PracticalExerciseId
        modelBuilder.Entity<PracticalExerciseAttempt>(entity =>
        {
            entity.HasKey(a => a.PracticalExerciseAttemptId);
            entity.HasIndex(a => new { a.LearnerId, a.PracticalExerciseId });
            entity.HasIndex(a => a.LearnerId);
        });

        // LessonProgress index on LearnerId + LessonId
        modelBuilder.Entity<LessonProgress>(entity =>
        {
            entity.HasKey(p => p.LessonProgressId);
            entity.HasIndex(p => new { p.LearnerId, p.LessonId }).IsUnique();
            entity.HasIndex(p => p.LearnerId);
        });

        // AssessmentAttempt index on LearnerId + LessonId
        modelBuilder.Entity<AssessmentAttempt>(entity =>
        {
            entity.HasKey(a => a.AssessmentAttemptId);
            entity.HasIndex(a => new { a.LearnerId, a.LessonId });
            entity.HasIndex(a => a.LearnerId);
        });

        // LessonSection
        modelBuilder.Entity<LessonSection>(entity =>
        {
            entity.HasKey(s => s.LessonSectionId);
            entity.Property(s => s.Title).HasMaxLength(200).IsRequired();
            entity.Property(s => s.SectionType).HasMaxLength(50);
        });

        // AssessmentQuestion
        modelBuilder.Entity<AssessmentQuestion>(entity =>
        {
            entity.HasKey(q => q.AssessmentQuestionId);
            entity.Property(q => q.QuestionText).IsRequired();
        });
    }
}
