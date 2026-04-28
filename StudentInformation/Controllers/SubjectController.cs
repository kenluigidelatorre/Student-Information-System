using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformation.Data;
using StudentInformation.Models;

public class SubjectsController : Controller
{
    private readonly ApplicationDbContext _context;
    public SubjectsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Subjects.Include(s => s.Instructor).ToListAsync());

    public IActionResult Create()
    {
        ViewData["InstructorId"] = new SelectList(_context.Instructors, "InstructorId", "LastName");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([Bind("SubjectId,Title,SubjectCode,Units,InstructorId")] Subject subject)
    {
        _context.Add(subject);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var subject = await _context.Subjects.FindAsync(id);
        if (subject == null) return NotFound();
        ViewData["InstructorId"] = new SelectList(_context.Instructors, "InstructorId", "LastName", subject.InstructorId);
        return View(subject);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("SubjectId,Title,SubjectCode,Units,InstructorId")] Subject subject)
    {
        if (id != subject.SubjectId) return NotFound();
        _context.Update(subject);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var subject = await _context.Subjects.Include(s => s.Instructor).FirstOrDefaultAsync(m => m.SubjectId == id);
        return subject == null ? NotFound() : View(subject);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject != null) _context.Subjects.Remove(subject);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}