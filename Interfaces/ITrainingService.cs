using AstroBase.API.DTOs;

namespace AstroBase.API.Interfaces;

public interface ITrainingService
{
    Task<List<CourseDto>> GetCoursesAsync(CancellationToken ct = default);
    Task<CourseDto?> GetCourseByIdAsync(Guid courseId, CancellationToken ct = default);
    Task<List<TrainingModuleDto>> GetModulesAsync(Guid learnerId, CancellationToken ct = default);
    Task<TrainingModuleDto?> GetModuleByIdAsync(Guid moduleId, Guid learnerId, CancellationToken ct = default);
    Task<List<LessonSummaryDto>> GetLessonsByModuleIdAsync(Guid moduleId, Guid learnerId, CancellationToken ct = default);
    Task<LessonDetailDto?> GetLessonByIdAsync(Guid lessonId, Guid learnerId, CancellationToken ct = default);
    Task<List<AssessmentQuestionDto>> GetLessonQuizAsync(Guid lessonId, CancellationToken ct = default);
    Task<LessonSummaryDto?> StartLessonAsync(Guid lessonId, Guid learnerId, CancellationToken ct = default);
    Task<LessonSummaryDto?> CompleteLessonAsync(Guid lessonId, Guid learnerId, CancellationToken ct = default);
    Task<SubmitQuizResponseDto> SubmitQuizAsync(Guid lessonId, Guid learnerId, SubmitQuizRequestDto request, CancellationToken ct = default);
    Task<List<PracticalExerciseDto>> GetPracticalExercisesAsync(Guid? moduleId, Guid learnerId, CancellationToken ct = default);
    Task<PracticalExerciseDto?> GetPracticalExerciseByIdAsync(Guid exerciseId, Guid learnerId, CancellationToken ct = default);
    Task<SubmitExerciseResponseDto> SubmitPracticalExerciseAsync(Guid exerciseId, Guid learnerId, SubmitExerciseRequestDto request, CancellationToken ct = default);
    Task<LearnerProgressDto> GetLearnerProgressAsync(Guid learnerId, CancellationToken ct = default);
    Task<List<LearnerActivityDto>> GetLearnerActivityAsync(Guid learnerId, CancellationToken ct = default);
}

