using Microsoft.EntityFrameworkCore;
using SCMS.Models;

namespace SCMS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure DateTime columns to use timestamp without time zone for date-only fields
            // This prevents PostgreSQL from requiring UTC DateTime values
            modelBuilder.Entity<Student>()
                .Property(s => s.DateOfBirth)
                .HasColumnType("timestamp without time zone");

            modelBuilder.Entity<Student>()
                .Property(s => s.EnrollmentDate)
                .HasColumnType("timestamp without time zone");

            modelBuilder.Entity<Enrollment>()
                .Property(e => e.EnrollmentDate)
                .HasColumnType("timestamp without time zone");

            // Configure relationships
            modelBuilder.Entity<Section>()
                .HasOne(s => s.Course)
                .WithMany(c => c.Sections)
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Section>()
                .HasOne(s => s.Instructor)
                .WithMany(i => i.Sections)
                .HasForeignKey(s => s.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Section)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.SectionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate enrollments
            modelBuilder.Entity<Enrollment>()
                .HasIndex(e => new { e.StudentId, e.SectionId })
                .IsUnique();
        }

        public override int SaveChanges()
        {
            // Normalize DateTime values for PostgreSQL compatibility
            // Since we're using 'timestamp without time zone', we need DateTime.Kind = Unspecified
            NormalizeDateTimeValues();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Normalize DateTime values for PostgreSQL compatibility
            // Since we're using 'timestamp without time zone', we need DateTime.Kind = Unspecified
            NormalizeDateTimeValues();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void NormalizeDateTimeValues()
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
                {
                    foreach (var property in entry.Properties)
                    {
                        // Handle both DateTime and DateTime? types
                        if (property.Metadata.ClrType == typeof(DateTime) || 
                            property.Metadata.ClrType == typeof(DateTime?))
                        {
                            if (property.CurrentValue is DateTime dateTime)
                            {
                                // Convert to Unspecified kind for 'timestamp without time zone' columns
                                if (dateTime.Kind != DateTimeKind.Unspecified)
                                {
                                    property.CurrentValue = DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified);
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}

