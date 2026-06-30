using apbd_cw9_s29592.Data;
using apbd_cw9_s29592.DTOs;
using apbd_cw9_s29592.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw9_s29592.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController(UniversityTasksDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateSubmission([FromBody] CreateSubmissionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) || !dto.RepositoryUrl.StartsWith("https://"))
            return BadRequest("RepositoryUrl must start with https://.");

        var student = await db.Students.FirstOrDefaultAsync(s => s.StudentId == dto.StudentId);
        if (student is null)
            return NotFound("Student not found.");
        if (!student.IsActive)
            return BadRequest("Student is not active.");

        var assignment = await db.Assignments
            .Include(a => a.Course)
            .FirstOrDefaultAsync(a => a.AssignmentId == dto.AssignmentId);
        if (assignment is null)
            return NotFound("Assignment not found.");
        if (!assignment.IsPublished)
            return BadRequest("Assignment is not published.");

        var isEnrolled = await db.Enrollments.AnyAsync(e =>
            e.StudentId == dto.StudentId &&
            e.CourseId == assignment.CourseId &&
            (e.Status == "Active" || e.Status == "Completed"));
        if (!isEnrolled)
            return BadRequest("Student is not enrolled in the course for this assignment.");

        var alreadySubmitted = await db.Submissions.AnyAsync(s =>
            s.AssignmentId == dto.AssignmentId &&
            s.StudentId == dto.StudentId);
        if (alreadySubmitted)
            return Conflict("Student has already submitted this assignment.");

        var now = DateTime.UtcNow;
        var status = assignment.IsOverdue(now) ? "Late" : "Submitted";

        var submission = new Submission
        {
            AssignmentId = dto.AssignmentId,
            StudentId = dto.StudentId,
            RepositoryUrl = dto.RepositoryUrl,
            SubmittedAt = now,
            Status = status
        };

        db.Submissions.Add(submission);
        await db.SaveChangesAsync();

        await db.Entry(submission).Reference(s => s.Student).LoadAsync();
        await db.Entry(submission).Reference(s => s.Assignment).LoadAsync();

        return CreatedAtAction(null, new { id = submission.SubmissionId }, MapToDto(submission));
    }

    [HttpPut("{idSubmission}/grade")]
    public async Task<IActionResult> GradeSubmission(int idSubmission, [FromBody] GradeSubmissionDto dto)
    {
        var submission = await db.Submissions
            .Include(s => s.Assignment)
            .Include(s => s.Student)
            .FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);

        if (submission is null)
            return NotFound("Submission not found.");
        if (dto.Score < 0)
            return BadRequest("Score cannot be negative.");
        if (dto.Score > submission.Assignment.MaxPoints)
            return BadRequest($"Score cannot exceed MaxPoints ({submission.Assignment.MaxPoints}).");

        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = "Graded";

        await db.SaveChangesAsync();

        return Ok(MapToDto(submission));
    }

    [HttpDelete("{idSubmission}")]
    public async Task<IActionResult> DeleteSubmission(int idSubmission)
    {
        var submission = await db.Submissions.FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);

        if (submission is null)
            return NotFound("Submission not found.");
        if (submission.Status == "Graded")
            return BadRequest("Cannot delete a graded submission.");

        db.Submissions.Remove(submission);
        await db.SaveChangesAsync();

        return NoContent();
    }

    private static SubmissionDto MapToDto(Submission s) => new(
        s.SubmissionId,
        new StudentRefDto(s.Student.StudentId, s.Student.FullName, s.Student.IndexNumber),
        new AssignmentRefDto(s.Assignment.AssignmentId, s.Assignment.Title),
        s.RepositoryUrl,
        s.Status,
        s.Score,
        s.Feedback);
}
