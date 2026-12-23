using LearnHub.Data;
using LearnHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Controllers;

[Authorize]
public class QuizController : Controller
{
    private readonly LearnContext _db;

    public QuizController(LearnContext db) { _db = db; }

    private Student? Me()
    {
        var email = User.Identity!.Name;
        return _db.Students.FirstOrDefault(s => s.Email == email);
    }

    private bool IsEnrolled(int courseId)
    {
        var me = Me();
        return me != null && _db.Enrollments.Any(e => e.StudentId == me.Id && e.CourseId == courseId);
    }

    public async Task<IActionResult> Take(int id)
    {
        var quiz = await _db.Quizzes.Include(q => q.Course).Include(q => q.Questions).FirstOrDefaultAsync(q => q.Id == id);
        if (quiz == null) return NotFound();
        if (!IsEnrolled(quiz.CourseId)) return RedirectToAction("Details", "Catalog", new { id = quiz.CourseId });
        return View(quiz);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(int id, Dictionary<int, string> answers)
    {
        var quiz = await _db.Quizzes.Include(q => q.Course).Include(q => q.Questions).FirstOrDefaultAsync(q => q.Id == id);
        var me = Me();
        if (quiz == null || me == null) return NotFound();
        if (!IsEnrolled(quiz.CourseId)) return RedirectToAction("Details", "Catalog", new { id = quiz.CourseId });

        var vm = new QuizResultVm { Quiz = quiz, Total = quiz.Questions.Count };
        foreach (var q in quiz.Questions)
        {
            answers.TryGetValue(q.Id, out var chosen);
            vm.Items.Add(new QuestionResult { Question = q, Chosen = chosen });
            if (chosen == q.CorrectOption) vm.Score++;
        }
        vm.Percent = vm.Total == 0 ? 0 : vm.Score * 100 / vm.Total;

        _db.QuizAttempts.Add(new QuizAttempt { StudentId = me.Id, QuizId = id, Score = vm.Score, Total = vm.Total, Percent = vm.Percent });
        await _db.SaveChangesAsync();

        return View("Result", vm);
    }
}
