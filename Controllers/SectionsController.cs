using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SCMS.Data;
using SCMS.Models;

namespace SCMS.Controllers
{
    public class SectionsController : Controller
    {
        private readonly AppDbContext _context;

        public SectionsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Sections
        public async Task<IActionResult> Index(string searchString)
        {
            var sections = _context.Sections
                .Include(s => s.Course)
                .Include(s => s.Instructor)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                sections = sections.Where(s => s.SectionNumber.Contains(searchString) ||
                                              s.Course.CourseCode.Contains(searchString) ||
                                              s.Course.CourseName.Contains(searchString) ||
                                              s.Instructor.LastName.Contains(searchString));
            }

            return View(await sections.OrderBy(s => s.Course.CourseCode).ThenBy(s => s.SectionNumber).ToListAsync());
        }

        // GET: Sections/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var section = await _context.Sections
                .Include(s => s.Course)
                .Include(s => s.Instructor)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Student)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (section == null)
            {
                return NotFound();
            }

            return View(section);
        }


        // GET: Section/Create
        public IActionResult Create()
        {
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseCode");
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "FullName");

            return View();
        }

        // POST: Section/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Section section)
        {
            if (ModelState.IsValid)
            {
                _context.Add(section);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Section created successfully!";
                return RedirectToAction(nameof(Index));
            }

            // Repopulate dropdowns when validation fails
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseCode", section.CourseId);
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "FullName", section.InstructorId);

            return View(section);
        }



        

        // GET: Sections/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var section = await _context.Sections.FindAsync(id);
            if (section == null)
            {
                return NotFound();
            }
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseCode", section.CourseId);
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "FullName", section.InstructorId);
            return View(section);
        }

        // POST: Sections/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SectionNumber,CourseId,InstructorId,Semester,Year,Capacity,DaysOfWeek,Time,Room")] Section section)
        {
            if (id != section.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(section);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Section updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SectionExists(section.Id))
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
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseCode", section.CourseId);
            ViewData["InstructorId"] = new SelectList(_context.Instructors, "Id", "FullName", section.InstructorId);
            return View(section);
        }

        // GET: Sections/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var section = await _context.Sections
                .Include(s => s.Course)
                .Include(s => s.Instructor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (section == null)
            {
                return NotFound();
            }

            return View(section);
        }

        // POST: Sections/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var section = await _context.Sections.FindAsync(id);
            if (section != null)
            {
                _context.Sections.Remove(section);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Section deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool SectionExists(int id)
        {
            return _context.Sections.Any(e => e.Id == id);
        }
    }
}

