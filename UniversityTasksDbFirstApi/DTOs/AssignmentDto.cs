namespace apbd_cw9_s29592.DTOs;

public record AssignmentDto(
    int AssignmentId,
    string Title,
    DateTime DueDate,
    int MaxPoints,
    bool IsPublished,
    int SubmissionCount);
