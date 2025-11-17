# Student Course Management System (SCMS)

A fully functional and animated web application for managing student courses, enrollments, grades, and academic reports.

## 🧱 Tech Stack

- **Frontend**: ASP.NET Core MVC with Razor Pages
- **Backend**: C# (.NET 8)
- **Database**: PostgreSQL with Entity Framework Core
- **Styling**: Bootstrap 5 + Custom CSS animations + AOS (Animate On Scroll) + GSAP
- **ORM Provider**: Npgsql.EntityFrameworkCore.PostgreSQL
- **Icons**: Font Awesome
- **Validation**: Data Annotations + Bootstrap validation feedback
- **Charts**: Chart.js for grade and course reports

## 🎯 Features

### Core Functionality
- ✅ **Dashboard** - Animated statistics cards with dynamic counters
- ✅ **Student Management** - Full CRUD operations with validation
- ✅ **Course Management** - Course catalog with search and filtering
- ✅ **Instructor Management** - Instructor profiles and assignments
- ✅ **Section Management** - Course sections with schedule information
- ✅ **Enrollment Management** - Student enrollment with duplicate prevention
- ✅ **Grade Tracking** - Grade assignment and score management
- ✅ **Report Generation** - Student transcripts, course enrollments, and grade distribution charts

### UI/UX Features
- ✨ Animated loading screen
- ✨ Custom cursor effects (desktop only)
- ✨ Smooth page transitions with GSAP
- ✨ Scroll animations with AOS
- ✨ Hover effects on cards and buttons
- ✨ Ripple button effects
- ✨ Animated form validations
- ✨ Responsive mobile-first design

## 📋 Prerequisites

Before you begin, ensure you have the following installed:

1. **.NET 8 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **PostgreSQL** - [Download here](https://www.postgresql.org/download/)
3. **Visual Studio 2022** or **Visual Studio Code** (optional but recommended)

## 🚀 Setup Instructions

### 1. Clone or Download the Project

```bash
# If using git
git clone <repository-url>
cd "Final Project"
```

### 2. Configure PostgreSQL Database

1. Install PostgreSQL if you haven't already
2. Create a new database:
   ```sql
   CREATE DATABASE scms_db;
   ```
3. Note your PostgreSQL credentials:
   - Host: `localhost` (default)
   - Port: `5432` (default)
   - Username: `postgres` (default)
   - Password: Your PostgreSQL password

### 3. Update Connection String

Edit `appsettings.json` and update the connection string with your PostgreSQL credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=scms_db;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

Replace `YOUR_PASSWORD` with your actual PostgreSQL password.

### 4. Install Dependencies

Open a terminal in the project directory and run:

```bash
dotnet restore
```

### 5. Create and Seed Database

The application uses `EnsureCreated()` which will automatically create the database and tables on first run. The seed data will be populated automatically.

Alternatively, you can use Entity Framework migrations:

```bash
# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migration to database
dotnet ef database update
```

### 6. Run the Application

```bash
dotnet run
```

Or use Visual Studio:
- Press `F5` to run with debugging
- Press `Ctrl+F5` to run without debugging

The application will be available at:
- `https://localhost:5001` (HTTPS)
- `http://localhost:5000` (HTTP)

## 📁 Project Structure

```
SCMS/
├── Controllers/          # MVC Controllers
│   ├── HomeController.cs
│   ├── StudentsController.cs
│   ├── CoursesController.cs
│   ├── InstructorsController.cs
│   ├── SectionsController.cs
│   ├── EnrollmentsController.cs
│   ├── GradesController.cs
│   └── ReportsController.cs
├── Models/              # Entity Models
│   ├── Student.cs
│   ├── Course.cs
│   ├── Instructor.cs
│   ├── Section.cs
│   └── Enrollment.cs
├── Views/               # Razor Views
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── Home/
│   ├── Students/
│   ├── Courses/
│   ├── Instructors/
│   ├── Sections/
│   ├── Enrollments/
│   ├── Grades/
│   └── Reports/
├── Data/
│   └── AppDbContext.cs    # Database Context
├── wwwroot/              # Static Files
│   ├── css/
│   │   └── site.css      # Custom styles and animations
│   └── js/
│       └── site.js       # Custom JavaScript and GSAP animations
├── appsettings.json      # Configuration
├── Program.cs            # Application entry point
└── SCMS.csproj          # Project file
```

## 🗄️ Database Schema

### Entities and Relationships

- **Student** (1) ↔ (Many) **Enrollment** ↔ (Many) **Section**
- **Course** (1) → (Many) **Section**
- **Instructor** (1) → (Many) **Section**
- **Section** (1) ↔ (Many) **Enrollment** ↔ (Many) **Student**

### Seed Data

The application includes seed data for:
- 4 Courses (CS101, MATH201, ENG101, PHYS101)
- 4 Instructors
- 4 Sections
- 3 Students
- 6 Enrollments with sample grades

## 🎨 Animation Features

### Loading Screen
- Animated spinner with institution branding
- Smooth fade-out transition

### Custom Cursor
- Glowing circle that follows mouse movement
- Scale animation on interactive elements
- Desktop only (hidden on mobile)

### GSAP Animations
- Page load animations
- Card stagger effects
- Scroll-triggered animations
- Form validation animations

### AOS (Animate On Scroll)
- Fade-up animations for cards
- Staggered delays for sequential elements
- One-time animations for performance

### CSS Animations
- Hover effects on cards and buttons
- Ripple button effects
- Smooth transitions
- Table row hover effects

## 🔧 Troubleshooting

### Database Connection Issues

1. **Verify PostgreSQL is running:**
   ```bash
   # Windows
   services.msc (check PostgreSQL service)
   
   # Linux/Mac
   sudo systemctl status postgresql
   ```

2. **Check connection string** in `appsettings.json`

3. **Verify database exists:**
   ```sql
   \l  -- List databases in psql
   ```

### Migration Issues

If you encounter migration errors:

```bash
# Remove existing migrations
dotnet ef migrations remove

# Create new migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

### Port Already in Use

If port 5000 or 5001 is already in use:

1. Edit `Properties/launchSettings.json`
2. Change the port numbers
3. Or kill the process using the port:
   ```bash
   # Windows
   netstat -ano | findstr :5000
   taskkill /PID <PID> /F
   ```

## 📝 Usage Guide

### Adding a Student
1. Navigate to **Students** → **Add New Student**
2. Fill in the required fields
3. Click **Create Student**

### Creating a Course
1. Navigate to **Courses** → **Add New Course**
2. Enter course code, name, credits, and description
3. Click **Create Course**

### Enrolling a Student
1. Navigate to **Enrollments** → **New Enrollment**
2. Select a student and section
3. The system will prevent duplicate enrollments and check capacity

### Assigning Grades
1. Navigate to **Grades**
2. Filter by section (optional)
3. Click **Edit Grade** for an enrollment
4. Enter score and/or grade
5. Score automatically calculates grade if grade is not provided

### Generating Reports
1. Navigate to **Reports** dropdown
2. Select report type:
   - **Student Transcript** - View all courses and grades for a student
   - **Course Enrollment** - View all students enrolled in a course
   - **Grade Distribution** - View grade distribution chart for a course

## 🎯 Future Enhancements

- [ ] User authentication and role-based access (Admin, Instructor, Student)
- [ ] Dark/light mode toggle
- [ ] Notification system for enrollment and grade updates
- [ ] Export reports to PDF/CSV
- [ ] Advanced search and filtering
- [ ] Email notifications
- [ ] Calendar view for schedules
- [ ] Attendance tracking

## 📄 License

This project is created for educational purposes.

## 👨‍💻 Development

### Adding New Features

1. Create model in `Models/` directory
2. Add DbSet to `AppDbContext.cs`
3. Create controller in `Controllers/` directory
4. Create views in `Views/[ControllerName]/` directory
5. Update navigation in `Views/Shared/_Layout.cshtml`

### Customizing Animations

- **GSAP animations**: Edit `wwwroot/js/site.js`
- **CSS animations**: Edit `wwwroot/css/site.css`
- **AOS settings**: Modify AOS.init() in `site.js`

## 🐛 Known Issues

- Custom cursor may not work on all browsers (disabled on mobile)
- Some animations may be disabled on slower devices for performance

## 📞 Support

For issues or questions, please check:
1. This README
2. Entity Framework Core documentation
3. PostgreSQL documentation
4. ASP.NET Core MVC documentation

---

**Built with ❤️ using ASP.NET Core MVC and modern web technologies**

