using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SCMS.Data;
using SCMS.Models;

namespace SCMS.Controllers
{
    public class GradesController : Controller
    {
        private readonly AppDbContext _context;

        public GradesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Grades
        public async Task<IActionResult> Index(int? sectionId)
        {
            var enrollments = _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Section)
                    .ThenInclude(s => s.Course)
                .Include(e => e.Section)
                    .ThenInclude(s => s.Instructor)
                .AsQueryable();

            if (sectionId.HasValue)
            {
                enrollments = enrollments.Where(e => e.SectionId == sectionId.Value);
            }

            var sections = await _context.Sections
                .Include(s => s.Course)
                .OrderBy(s => s.Course.CourseCode)
                .ThenBy(s => s.SectionNumber)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.SectionNumber} - {s.Course.CourseCode}",
                    Selected = sectionId.HasValue && s.Id == sectionId.Value
                })
                .ToListAsync();

            ViewBag.Sections = sections;

            return View(await enrollments.OrderBy(e => e.Student.LastName).ToListAsync());
        }

        // GET: Grades/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Section)
                    .ThenInclude(s => s.Course)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (enrollment == null)
            {
                return NotFound();
            }

            return View(enrollment);
        }

        // POST: Grades/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StudentId,SectionId,EnrollmentDate,Grade,Score")] Enrollment enrollment)
        {
            if (id != enrollment.Id)
            {
                return NotFound();
            }

            // Auto-calculate grade from score if score is provided
            if (enrollment.Score.HasValue && string.IsNullOrEmpty(enrollment.Grade))
            {
                enrollment.Grade = enrollment.Score.Value switch
                {
                    >= 90 => "A",
                    >= 80 => "B",
                    >= 70 => "C",
                    >= 60 => "D",
                    _ => "F"
                };
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(enrollment);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Grade updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EnrollmentExists(enrollment.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            var enrollmentData = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Section)
                    .ThenInclude(s => s.Course)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (enrollmentData == null)
            {
                return NotFound();
            }

            return View(enrollmentData);
        }

        private bool EnrollmentExists(int id)
        {
            return _context.Enrollments.Any(e => e.Id == id);
        }
    }
}

