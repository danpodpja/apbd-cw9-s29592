using apbd_cw9_s29592.Data;
using apbd_cw9_s29592.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw9_s29592.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController(UniversityTasksDbContext db) : ControllerBase
{
    [HttpGet("{idStudent}/dashboard")]
    public async Task<IActionResult> GetDashboard(int idStudent)
    {
        var student = await db.Students
            .AsNoTracking()
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
            .Include(s => s.Submissions)
                .ThenInclude(sub => sub.Assignment)
            .FirstOrDefaultAsync(s => s.StudentId == idStudent);

        if (student is null)
            return NotFound($"Student {idStudent} not found.");

        var dto = new StudentDashboardDto(
            student.StudentId,
            student.IndexNumber,
            student.FullName,
            student.IsActive,
            student.Enrollments.Select(e => new EnrollmentInfoDto(
                e.CourseId,
                e.Course.Code,
                e.Course.Name,
                e.Status)).ToList(),
            student.Submissions.Select(sub => new SubmissionInfoDto(
                sub.SubmissionId,
                sub.Assignment.Title,
                sub.RepositoryUrl,
                sub.Status,
                sub.Score,
                sub.Feedback)).ToList());

        return Ok(dto);
    }
}
