using apbd_cw9_s29592.Data;
using apbd_cw9_s29592.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw9_s29592.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(UniversityTasksDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCourses([FromQuery] bool activeOnly = false)
    {
        var query = db.Courses.AsNoTracking();

        if (activeOnly)
            query = query.Where(c => c.IsActive);

        var courses = await query
            .Select(c => new CourseDto(
                c.CourseId,
                c.Code,
                c.Name,
                c.Credits,
                c.IsActive,
                c.Assignments.Count))
            .ToListAsync();

        return Ok(courses);
    }

    [HttpGet("{idCourse}/assignments")]
    public async Task<IActionResult> GetAssignments(int idCourse, [FromQuery] bool publishedOnly = false)
    {
        var courseExists = await db.Courses.AsNoTracking()
            .AnyAsync(c => c.CourseId == idCourse);

        if (!courseExists)
            return NotFound($"Course {idCourse} not found.");

        var query = db.Assignments.AsNoTracking()
            .Where(a => a.CourseId == idCourse);

        if (publishedOnly)
            query = query.Where(a => a.IsPublished);

        var assignments = await query
            .Select(a => new AssignmentDto(
                a.AssignmentId,
                a.Title,
                a.DueDate,
                a.MaxPoints,
                a.IsPublished,
                a.Submissions.Count))
            .ToListAsync();

        return Ok(assignments);
    }
}
