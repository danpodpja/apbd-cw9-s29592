namespace apbd_cw9_s29592.DTOs;

public record CourseDto(
    int CourseId,
    string Code,
    string Name,
    int Credits,
    bool IsActive,
    int AssignmentCount);
