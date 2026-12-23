using LearnHub.Data;
using LearnHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Controllers;

[Authorize]
public class ProgressController : Controller
{
    private readonly LearnContext _db;

    public ProgressController(LearnContext db) { _db = db; }

    public async Task<IActionResult> Certificate(int id)
    {
        var email = User.Identity!.Name;
        var me = await _db.Students.FirstOrDefaultAsync(s => s.Email == email);
        var enrollment = await _db.Enrollments.Include(x => x.Course).FirstOrDefaultAsync(x => x.Id == id);
        if (me == null || enrollment == null || enrollment.StudentId != me.Id || enrollment.Progress < 100)
            return NotFound();

        ViewBag.Student = me.FullName;
        return View(enrollment);
    }

    public async Task<IActionResult> Index()
    {
        var email = User.Identity!.Name;
        var me = await _db.Students.FirstOrDefaultAsync(s => s.Email == email);
        var items = new List<ProgressItem>();

        if (me != null)
        {
            var enrollments = await _db.Enrollments
                .Include(e => e.Course).ThenInclude(c => c!.Category)
                .Where(e => e.StudentId == me.Id)
                .ToListAsync();

            var doneIds = _db.LessonProgresses.Where(p => p.StudentId == me.Id).Select(p => p.LessonId).ToHashSet();

            foreach (var e in enrollments)
            {
                var lessons = await _db.Lessons.Where(l => l.CourseId == e.CourseId).OrderBy(l => l.Position).ToListAsync();
                items.Add(new ProgressItem
                {
                    Enrollment = e,
                    Total = lessons.Count,
                    Done = lessons.Count(l => doneIds.Contains(l.Id)),
                    Next = lessons.FirstOrDefault(l => !doneIds.Contains(l.Id))
                });
            }
        }
        return View(items);
    }
}

