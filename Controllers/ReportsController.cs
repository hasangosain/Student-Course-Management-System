using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCMS.Data;
using SCMS.Models;

namespace SCMS.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Reports/StudentTranscript
        public async Task<IActionResult> StudentTranscript(int? studentId)
        {
            var students = await _context.Students.OrderBy(s => s.LastName).ToListAsync();
            ViewData["Students"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(students, "Id", "FullName", studentId);

            if (!studentId.HasValue)
            {
                return View(new List<Enrollment>());
            }

            var enrollments = await _context.Enrollments
                .Include(e => e.Section)
                    .ThenInclude(s => s.Course)
                .Include(e => e.Section)
                    .ThenInclude(s => s.Instructor)
                .Where(e => e.StudentId == studentId.Value)
                .OrderBy(e => e.Section.Course.CourseCode)
                .ToListAsync();

            var student = await _context.Students.FindAsync(studentId.Value);
            ViewData["Student"] = student;

            // Calculate GPA
            var gradedEnrollments = enrollments.Where(e => e.GradePoints.HasValue && e.Section.Course != null).ToList();
            if (gradedEnrollments.Any())
            {
                var totalPoints = gradedEnrollments.Sum(e => e.GradePoints!.Value * e.Section.Course.Credits);
                var totalCredits = gradedEnrollments.Sum(e => e.Section.Course.Credits);
                ViewData["GPA"] = totalCredits > 0 ? (totalPoints / totalCredits).ToString("F2") : "0.00";
            }
            else
            {
                ViewData["GPA"] = "N/A";
            }

            return View(enrollments);
        }

        // GET: Reports/CourseEnrollment
        public async Task<IActionResult> CourseEnrollment(int? courseId)
        {
            var courses = await _context.Courses.OrderBy(c => c.CourseCode).ToListAsync();
            ViewData["Courses"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(courses, "Id", "CourseCode", courseId);

            if (!courseId.HasValue)
            {
                return View(new List<Enrollment>());
            }

            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Section)
                    .ThenInclude(s => s.Course)
                .Include(e => e.Section)
                    .ThenInclude(s => s.Instructor)
                .Where(e => e.Section.CourseId == courseId.Value)
                .OrderBy(e => e.Student.LastName)
                .ToListAsync();

            var course = await _context.Courses.FindAsync(courseId.Value);
            ViewData["Course"] = course;

            return View(enrollments);
        }

        // GET: Reports/GradeDistribution
        public async Task<IActionResult> GradeDistribution(int? courseId)
        {
            var courses = await _context.Courses.OrderBy(c => c.CourseCode).ToListAsync();
            ViewData["Courses"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(courses, "Id", "CourseCode", courseId);

            if (!courseId.HasValue)
            {
                return View(new Dictionary<string, int>());
            }

            var enrollments = await _context.Enrollments
                .Include(e => e.Section)
                .Where(e => e.Section.CourseId == courseId.Value && !string.IsNullOrEmpty(e.Grade))
                .ToListAsync();

            var gradeDistribution = enrollments
                .GroupBy(e => e.Grade!)
                .ToDictionary(g => g.Key, g => g.Count());

            var course = await _context.Courses.FindAsync(courseId.Value);
            ViewData["Course"] = course;

            return View(gradeDistribution);
        }
    }
}

