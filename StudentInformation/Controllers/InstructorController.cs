using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformation.Data;
using StudentInformation.Models;

public class InstructorsController : Controller
{
    private readonly ApplicationDbContext _context;
    public InstructorsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Instructors.Include(i => i.Department).ToListAsync());

    public IActionResult Create()
    {
        ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("InstructorId,FirstName,LastName,Email,Specialization,DepartmentId")] Instructor instructor)
    {
        _context.Add(instructor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var instructor = await _context.Instructors.Include(i => i.Department).FirstOrDefaultAsync(m => m.InstructorId == id);
        return instructor == null ? NotFound() : View(instructor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var instructor = await _context.Instructors.FindAsync(id);
        try
        {
            if (instructor != null) _context.Instructors.Remove(instructor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Cannot delete instructor while they have assigned Subjects.";
            return RedirectToAction(nameof(Index));
        }
    }
}