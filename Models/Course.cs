using System.ComponentModel.DataAnnotations;

namespace Online_Course_Registration_System.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Course code is required")]
        [StringLength(10, ErrorMessage = "Course code cannot exceed 10 characters")]
        public string CourseCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course name is required")]
        [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
        public string CourseName { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(1, 6, ErrorMessage = "Credits must be between 1 and 6")]
        public int Credits { get; set; }

        // Navigation property
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        // ENCAPSULATION: Get enrolled student count
        public int GetEnrolledCount()
        {
            return Enrollments.Count;
        }
    }
}
