namespace apbd_cw9_s29592.DTOs;

public record EnrollmentInfoDto(
    int CourseId,
    string CourseCode,
    string CourseName,
    string Status);

public record SubmissionInfoDto(
    int SubmissionId,
    string AssignmentTitle,
    string RepositoryUrl,
    string Status,
    int? Score,
    string? Feedback);

public record StudentDashboardDto(
    int StudentId,
    string IndexNumber,
    string FullName,
    bool IsActive,
    List<EnrollmentInfoDto> Enrollments,
    List<SubmissionInfoDto> Submissions);
