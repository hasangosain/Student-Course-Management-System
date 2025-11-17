using SCMS.Models;

namespace SCMS.Models
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalEnrollments { get; set; }
        public List<Enrollment> RecentEnrollments { get; set; } = new();
    }
}

