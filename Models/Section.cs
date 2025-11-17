using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMS.Models
{
    //public class Section
    //{
    //    [Key]
    //    public int Id { get; set; }

    //    [Required(ErrorMessage = "Section number is required")]
    //    [StringLength(20, ErrorMessage = "Section number cannot exceed 20 characters")]
    //    [Display(Name = "Section Number")]
    //    public string SectionNumber { get; set; } = string.Empty;

    //    [Range(1, int.MaxValue, ErrorMessage = "Please select a course.")]
    //    [Display(Name = "Course")]
    //    public int CourseId { get; set; }

    //    [Range(1, int.MaxValue, ErrorMessage = "Please select an instructor.")]
    //    [Display(Name = "Instructor")]
    //    public int InstructorId { get; set; }

    //    [Required(ErrorMessage = "Semester is required")]
    //    [StringLength(20)]
    //    public string Semester { get; set; } = string.Empty;

    //    [Required(ErrorMessage = "Year is required")]
    //    [Range(2020, 2030, ErrorMessage = "Year must be between 2020 and 2030")]
    //    public int Year { get; set; }

    //    [Required(ErrorMessage = "Capacity is required")]
    //    [Range(1, 100, ErrorMessage = "Capacity must be between 1 and 100")]
    //    public int Capacity { get; set; }

    //    [StringLength(50)]
    //    [Display(Name = "Days of Week")]
    //    public string? DaysOfWeek { get; set; }

    //    [StringLength(50)]
    //    [Display(Name = "Time")]
    //    public string? Time { get; set; }

    //    [StringLength(100)]
    //    [Display(Name = "Room")]
    //    public string? Room { get; set; }

    //    // Navigation properties
    //    [ForeignKey("CourseId")]
    //    public virtual Course Course { get; set; } = null!;

    //    [ForeignKey("InstructorId")]
    //    public virtual Instructor Instructor { get; set; } = null!;

    //    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    //    [NotMapped]
    //    [Display(Name = "Section Info")]
    //    public string SectionInfo => $"{SectionNumber} - {Course?.CourseCode}";
    //}

    public class Section
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Section number is required")]
        [StringLength(20, ErrorMessage = "Section number cannot exceed 20 characters")]
        [Display(Name = "Section Number")]
        public string SectionNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Please select a course")]
        public int CourseId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select an instructor")]
        public int InstructorId { get; set; }

        [Required(ErrorMessage = "Semester is required")]
        [StringLength(20)]
        public string Semester { get; set; } = string.Empty;

        [Required(ErrorMessage = "Year is required")]
        [Range(2020, 2030, ErrorMessage = "Year must be between 2020 and 2030")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 100, ErrorMessage = "Capacity must be between 1 and 100")]
        public int Capacity { get; set; }

        [StringLength(50)]
        [Display(Name = "Days of Week")]
        public string? DaysOfWeek { get; set; }

        [StringLength(50)]
        [Display(Name = "Time")]
        public string? Time { get; set; }

        [StringLength(100)]
        [Display(Name = "Room")]
        public string? Room { get; set; }

        // Navigation properties — EXCLUDED from validation
        [ForeignKey("CourseId")]
        [ValidateNever]
        public virtual Course Course { get; set; } = null!;

        [ForeignKey("InstructorId")]
        [ValidateNever]
        public virtual Instructor Instructor { get; set; } = null!;

        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        [NotMapped]
        [Display(Name = "Section Info")]
        public string SectionInfo => $"{SectionNumber} - {Course?.CourseCode}";
    }
}

