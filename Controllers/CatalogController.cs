using LearnHub.Data;
using LearnHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Controllers;

[Authorize]
public class CatalogController : Controller
{
    private readonly LearnContext _db;

    public CatalogController(LearnContext db) { _db = db; }

    private Student? Me()
    {
        var email = User.Identity!.Name;
        return _db.Students.FirstOrDefault(s => s.Email == email);
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var q = _db.Courses.Include(c => c.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(c => c.Title.Contains(search) || c.Instructor.Contains(search));
        if (categoryId != null)
            q = q.Where(c => c.CategoryId == categoryId);

        var me = Me();
        ViewBag.Enrolled = me == null
            ? new HashSet<int>()
            : _db.Enrollments.Where(e => e.StudentId == me.Id).Select(e => e.CourseId).ToHashSet();
        ViewBag.Categories = await _db.Categories.ToListAsync();
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        return View(await q.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var course = await _db.Courses.Include(c => c.Category).FirstOrDefaultAsync(c => c.Id == id);
        if (course == null) return NotFound();

        var me = Me();
        ViewBag.Lessons = await _db.Lessons.Where(l => l.CourseId == id).OrderBy(l => l.Position).ToListAsync();
        ViewBag.Quizzes = await _db.Quizzes.Include(q => q.Questions).Where(q => q.CourseId == id).ToListAsync();
        ViewBag.Best = me == null
            ? new Dictionary<int, int>()
            : _db.QuizAttempts.Where(a => a.StudentId == me.Id).AsEnumerable()
                .GroupBy(a => a.QuizId).ToDictionary(g => g.Key, g => g.Max(a => a.Percent));
        ViewBag.Enrollment = me == null ? null : await _db.Enrollments.FirstOrDefaultAsync(e => e.StudentId == me.Id && e.CourseId == id);
        ViewBag.Done = me == null
            ? new HashSet<int>()
            : _db.LessonProgresses.Where(p => p.StudentId == me.Id).Select(p => p.LessonId).ToHashSet();
        return View(course);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(int courseId)
    {
        var me = Me();
        if (me != null && !_db.Enrollments.Any(e => e.StudentId == me.Id && e.CourseId == courseId))
        {
            _db.Enrollments.Add(new Enrollment { StudentId = me.Id, CourseId = courseId, EnrolledOn = DateTime.Today, Progress = 0 });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Details), new { id = courseId });
    }

    public async Task<IActionResult> MyCourses()
    {
        var me = Me();
        if (me == null) return View(new List<Enrollment>());

        var list = await _db.Enrollments
            .Include(e => e.Course).ThenInclude(c => c!.Category)
            .Where(e => e.StudentId == me.Id)
            .ToListAsync();
        return View(list);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int lessonId)
    {
        var me = Me();
        var lesson = await _db.Lessons.FindAsync(lessonId);
        if (me == null || lesson == null) return NotFound();

        var enrollment = await _db.Enrollments.FirstOrDefaultAsync(e => e.StudentId == me.Id && e.CourseId == lesson.CourseId);
        if (enrollment == null) return RedirectToAction(nameof(Details), new { id = lesson.CourseId });

        if (!_db.LessonProgresses.Any(p => p.StudentId == me.Id && p.LessonId == lessonId))
        {
            _db.LessonProgresses.Add(new LessonProgress { StudentId = me.Id, LessonId = lessonId });
            await _db.SaveChangesAsync();
        }

        var total = _db.Lessons.Count(l => l.CourseId == lesson.CourseId);
        var completed = _db.LessonProgresses.Count(p => p.StudentId == me.Id &&
            _db.Lessons.Any(l => l.Id == p.LessonId && l.CourseId == lesson.CourseId));
        enrollment.Progress = total == 0 ? 0 : completed * 100 / total;
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = lesson.CourseId });
    }
}

