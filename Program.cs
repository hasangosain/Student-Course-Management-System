using Microsoft.EntityFrameworkCore;
using SCMS.Data;
using SCMS.Models;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure PostgreSQL connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Ensure database is created and seeded - MUST complete before app starts
try
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        
        logger.LogInformation("=== Starting database initialization ===");
        
        // First, ensure the database exists (PostgreSQL requires database to exist before tables)
        try
        {
            var canConnect = context.Database.CanConnect();
            logger.LogInformation("Database connection: {Status}", canConnect ? "Connected" : "Failed");
        }
        catch (Exception dbEx)
        {
            logger.LogError(dbEx, "Cannot connect to database. Please ensure:");
            logger.LogError("1. PostgreSQL is running");
            logger.LogError("2. Database 'scms_db' exists (create it manually if needed)");
            logger.LogError("3. Connection string in appsettings.json is correct");
            logger.LogError("To create database manually, run: CREATE DATABASE scms_db;");
            throw;
        }
        
        // Now ensure tables exist
        logger.LogInformation("Ensuring tables exist...");
        var created = context.Database.EnsureCreated();
        
        if (created)
        {
            logger.LogInformation("Tables were created successfully.");
        }
        else
        {
            logger.LogInformation("Tables already exist.");
        }
        
        // Verify tables exist by trying to query
        try
        {
            var studentCount = context.Students.Count();
            logger.LogInformation($"✓ Verified: Students table exists (contains {studentCount} records).");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "✗ ERROR: Students table does not exist or cannot be queried!");
            logger.LogError("Attempting to force table creation...");
            
            // Try to delete and recreate
            try
            {
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
                logger.LogInformation("Tables recreated.");
            }
            catch (Exception recreateEx)
            {
                logger.LogError(recreateEx, "Failed to recreate tables.");
                throw;
            }
        }
        
        // Seed data if database is empty
        try
        {
            if (!context.Students.Any())
            {
                logger.LogInformation("Database is empty. Seeding initial data...");
                SeedDatabase(context);
                logger.LogInformation("✓ Database seeded successfully with {Count} students.", context.Students.Count());
            }
            else
            {
                logger.LogInformation("Database already contains data. Skipping seed.");
            }
        }
        catch (Exception seedEx)
        {
            logger.LogError(seedEx, "Error seeding database, but continuing...");
        }
        
        logger.LogInformation("=== Database initialization complete ===");
    }
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "CRITICAL ERROR: Failed to initialize database: {Message}", ex.Message);
    logger.LogError("Stack trace: {StackTrace}", ex.StackTrace);
    throw; // Re-throw to prevent app from starting with broken database
}

// Helper method to seed database
static void SeedDatabase(AppDbContext context)
{
    // Seed Courses
    if (!context.Courses.Any())
    {
        context.Courses.AddRange(
            new Course { Id = 1, CourseCode = "CS101", CourseName = "Introduction to Computer Science", Credits = 3, Department = "Computer Science", Description = "Fundamentals of computer science and programming" },
            new Course { Id = 2, CourseCode = "MATH201", CourseName = "Calculus I", Credits = 4, Department = "Mathematics", Description = "Differential and integral calculus" },
            new Course { Id = 3, CourseCode = "ENG101", CourseName = "English Composition", Credits = 3, Department = "English", Description = "Basic writing and composition skills" },
            new Course { Id = 4, CourseCode = "PHYS101", CourseName = "Physics I", Credits = 4, Department = "Physics", Description = "Mechanics and thermodynamics" }
        );
    }

    // Seed Instructors
    if (!context.Instructors.Any())
    {
        context.Instructors.AddRange(
            new Instructor { Id = 1, FirstName = "John", LastName = "Smith", Email = "john.smith@university.edu", PhoneNumber = "555-0101", Department = "Computer Science", OfficeLocation = "CS-201" },
            new Instructor { Id = 2, FirstName = "Sarah", LastName = "Johnson", Email = "sarah.johnson@university.edu", PhoneNumber = "555-0102", Department = "Mathematics", OfficeLocation = "MATH-305" },
            new Instructor { Id = 3, FirstName = "Michael", LastName = "Brown", Email = "michael.brown@university.edu", PhoneNumber = "555-0103", Department = "English", OfficeLocation = "ENG-102" },
            new Instructor { Id = 4, FirstName = "Emily", LastName = "Davis", Email = "emily.davis@university.edu", PhoneNumber = "555-0104", Department = "Physics", OfficeLocation = "PHYS-401" }
        );
    }

    // Seed Sections
    if (!context.Sections.Any())
    {
        context.Sections.AddRange(
            new Section { Id = 1, SectionNumber = "CS101-A", CourseId = 1, InstructorId = 1, Semester = "Fall", Year = 2024, Capacity = 30, DaysOfWeek = "Mon, Wed, Fri", Time = "10:00 AM - 11:00 AM", Room = "CS-101" },
            new Section { Id = 2, SectionNumber = "MATH201-A", CourseId = 2, InstructorId = 2, Semester = "Fall", Year = 2024, Capacity = 25, DaysOfWeek = "Tue, Thu", Time = "2:00 PM - 4:00 PM", Room = "MATH-201" },
            new Section { Id = 3, SectionNumber = "ENG101-A", CourseId = 3, InstructorId = 3, Semester = "Fall", Year = 2024, Capacity = 20, DaysOfWeek = "Mon, Wed", Time = "1:00 PM - 2:30 PM", Room = "ENG-105" },
            new Section { Id = 4, SectionNumber = "PHYS101-A", CourseId = 4, InstructorId = 4, Semester = "Fall", Year = 2024, Capacity = 28, DaysOfWeek = "Tue, Thu, Fri", Time = "9:00 AM - 10:30 AM", Room = "PHYS-301" }
        );
    }

    // Seed Students
    if (!context.Students.Any())
    {
        context.Students.AddRange(
            new Student { Id = 1, FirstName = "Alice", LastName = "Williams", Email = "alice.williams@student.edu", PhoneNumber = "555-1001", DateOfBirth = new DateTime(2000, 5, 15), Address = "123 Main St", EnrollmentDate = new DateTime(2024, 9, 1) },
            new Student { Id = 2, FirstName = "Bob", LastName = "Miller", Email = "bob.miller@student.edu", PhoneNumber = "555-1002", DateOfBirth = new DateTime(2001, 8, 22), Address = "456 Oak Ave", EnrollmentDate = new DateTime(2024, 9, 1) },
            new Student { Id = 3, FirstName = "Carol", LastName = "Garcia", Email = "carol.garcia@student.edu", PhoneNumber = "555-1003", DateOfBirth = new DateTime(2000, 3, 10), Address = "789 Pine Rd", EnrollmentDate = new DateTime(2024, 9, 1) }
        );
    }

    // Seed Enrollments
    if (!context.Enrollments.Any())
    {
        context.Enrollments.AddRange(
            new Enrollment { Id = 1, StudentId = 1, SectionId = 1, EnrollmentDate = new DateTime(2024, 9, 1), Grade = "A", Score = 95 },
            new Enrollment { Id = 2, StudentId = 1, SectionId = 2, EnrollmentDate = new DateTime(2024, 9, 1), Grade = "B", Score = 85 },
            new Enrollment { Id = 3, StudentId = 2, SectionId = 1, EnrollmentDate = new DateTime(2024, 9, 1), Grade = "A", Score = 92 },
            new Enrollment { Id = 4, StudentId = 2, SectionId = 3, EnrollmentDate = new DateTime(2024, 9, 1), Grade = "B", Score = 88 },
            new Enrollment { Id = 5, StudentId = 3, SectionId = 2, EnrollmentDate = new DateTime(2024, 9, 1), Grade = "A", Score = 96 },
            new Enrollment { Id = 6, StudentId = 3, SectionId = 4, EnrollmentDate = new DateTime(2024, 9, 1), Grade = "C", Score = 75 }
        );
    }

    context.SaveChanges();
}

app.Run();

