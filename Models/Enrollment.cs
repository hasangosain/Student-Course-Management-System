using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMS.Models
{

    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a student.")]
        [Display(Name = "Student")]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a section.")]
        [Display(Name = "Section")]
        public int SectionId { get; set; }

        [Required(ErrorMessage = "Enrollment date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Enrollment Date")]
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        [Display(Name = "Grade")]
        [StringLength(5)]
        public string? Grade { get; set; }

        [Range(0, 100, ErrorMessage = "Score must be between 0 and 100")]
        [Display(Name = "Score")]
        public decimal? Score { get; set; }

        // Navigation properties (EXCLUDE from validation!)
        [ForeignKey("StudentId")]
        [ValidateNever]
        public virtual Student Student { get; set; } = null!;

        [ForeignKey("SectionId")]
        [ValidateNever]
        public virtual Section Section { get; set; } = null!;

        [NotMapped]
        [Display(Name = "Grade Points")]
        public decimal? GradePoints
        {
            get
            {
                if (string.IsNullOrEmpty(Grade)) return null;
                return Grade switch
                {
                    "A" => 4.0m,
                    "B" => 3.0m,
                    "C" => 2.0m,
                    "D" => 1.0m,
                    "F" => 0.0m,
                    _ => null
                };
            }
        }
    }



}

