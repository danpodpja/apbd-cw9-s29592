namespace apbd_cw9_s29592.DTOs;

public record StudentRefDto(int StudentId, string FullName, string IndexNumber);

public record AssignmentRefDto(int AssignmentId, string Title);

public record SubmissionDto(
    int SubmissionId,
    StudentRefDto Student,
    AssignmentRefDto Assignment,
    string RepositoryUrl,
    string Status,
    int? Score,
    string? Feedback);
