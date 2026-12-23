using LearnHub.Data;
using LearnHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Controllers;

[Authorize(Roles = "Admin")]
public class LessonsController : Controller
{
    private readonly LearnContext _context;
    private readonly IWebHostEnvironment _env;

    public LessonsController(LearnContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Lessons.Include(l => l.Course).OrderBy(l => l.CourseId).ThenBy(l => l.Position).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var lesson = await _context.Lessons.Include(l => l.Course).FirstOrDefaultAsync(m => m.Id == id);
        if (lesson == null) return NotFound();
        return View(lesson);
    }

    public IActionResult Create()
    {
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Title");
        return View(new Lesson());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Content,Type,VideoUrl,Position,CourseId")] Lesson lesson, IFormFile? pdf)
    {
        Validate(lesson, pdf, null);
        if (ModelState.IsValid)
        {
            if (lesson.Type == "PDF") lesson.PdfFile = await SavePdf(pdf!);
            else lesson.PdfFile = null;
            _context.Add(lesson);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Title", lesson.CourseId);
        return View(lesson);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var lesson = await _context.Lessons.FindAsync(id);
        if (lesson == null) return NotFound();
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Title", lesson.CourseId);
        return View(lesson);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content,Type,VideoUrl,Position,CourseId")] Lesson lesson, IFormFile? pdf)
    {
        if (id != lesson.Id) return NotFound();
        var existing = await _context.Lessons.FindAsync(id);
        if (existing == null) return NotFound();

        Validate(lesson, pdf, existing.PdfFile);
        if (ModelState.IsValid)
        {
            existing.Title = lesson.Title;
            existing.Content = lesson.Content;
            existing.Type = lesson.Type;
            existing.Position = lesson.Position;
            existing.CourseId = lesson.CourseId;

            if (lesson.Type == "PDF")
            {
                existing.VideoUrl = null;
                if (pdf != null && pdf.Length > 0)
                {
                    DeletePdf(existing.PdfFile);
                    existing.PdfFile = await SavePdf(pdf);
                }
            }
            else
            {
                existing.VideoUrl = lesson.VideoUrl;
                DeletePdf(existing.PdfFile);
                existing.PdfFile = null;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        lesson.PdfFile = existing.PdfFile;
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Title", lesson.CourseId);
        return View(lesson);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var lesson = await _context.Lessons.Include(l => l.Course).FirstOrDefaultAsync(m => m.Id == id);
        if (lesson == null) return NotFound();
        return View(lesson);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var lesson = await _context.Lessons.FindAsync(id);
        if (lesson != null)
        {
            DeletePdf(lesson.PdfFile);
            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private void Validate(Lesson lesson, IFormFile? pdf, string? existingPdf)
    {
        if (lesson.Type == "PDF")
        {
            var hasNew = pdf != null && pdf.Length > 0;
            if (!hasNew && string.IsNullOrEmpty(existingPdf))
                ModelState.AddModelError("", "Please choose a PDF file.");
            if (hasNew && !Path.GetExtension(pdf!.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError("", "Only .pdf files are allowed.");
        }
        else if (string.IsNullOrWhiteSpace(lesson.VideoUrl))
        {
            ModelState.AddModelError("VideoUrl", "Please enter a video link.");
        }
    }

    private async Task<string> SavePdf(IFormFile pdf)
    {
        var folder = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(folder);
        var name = Guid.NewGuid().ToString("N") + ".pdf";
        using var stream = System.IO.File.Create(Path.Combine(folder, name));
        await pdf.CopyToAsync(stream);
        return name;
    }

    private void DeletePdf(string? name)
    {
        if (string.IsNullOrEmpty(name)) return;
        var path = Path.Combine(_env.WebRootPath, "uploads", name);
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }
}
