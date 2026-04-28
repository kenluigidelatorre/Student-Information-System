using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformation.Data;
using StudentInformation.Models;

namespace StudentInformation.Controllers
{
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EnrollmentsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            return View(await _context.Enrollments.Include(e => e.Student).Include(e => e.Subject).ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "LastName");
            ViewData["SubjectId"] = new SelectList(_context.Subjects, "SubjectId", "SubjectCode");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EnrollmentId,StudentId,SubjectId,SchoolYear,Semester,EnrollmentDate")] Enrollment enrollment)
        {
            // Critical Fix: Ensures columns are never NULL even if the form is empty
            if (string.IsNullOrEmpty(enrollment.SchoolYear)) enrollment.SchoolYear = "2025-2026";
            if (string.IsNullOrEmpty(enrollment.Semester)) enrollment.Semester = "1st Semester";

            if (!ModelState.IsValid || enrollment.SubjectId <= 0)
            {
                ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "LastName", enrollment.StudentId);
                ViewData["SubjectId"] = new SelectList(_context.Subjects, "SubjectId", "SubjectCode", enrollment.SubjectId);
                if (enrollment.SubjectId <= 0) ModelState.AddModelError("SubjectId", "Please select a valid subject.");
                return View(enrollment);
            }

            _context.Add(enrollment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Subject)
                .FirstOrDefaultAsync(m => m.EnrollmentId == id);
            return enrollment == null ? NotFound() : View(enrollment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment != null) _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}