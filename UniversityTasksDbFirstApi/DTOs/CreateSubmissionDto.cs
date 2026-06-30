namespace apbd_cw9_s29592.DTOs;

public record CreateSubmissionDto(
    int AssignmentId,
    int StudentId,
    string RepositoryUrl);
