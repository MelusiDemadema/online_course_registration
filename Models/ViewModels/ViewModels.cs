using System.ComponentModel.DataAnnotations;

namespace Online_Course_Registration_System.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // Student-specific fields
        [Display(Name = "Student ID (6 digits)")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Student ID must be exactly 6 digits")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Student ID must be exactly 6 digits")]
        public string? StudentId { get; set; }

        [Display(Name = "Programme")]
        public string? Programme { get; set; }

        [Display(Name = "Year Enrolled")]
        [Range(2000, 2030, ErrorMessage = "Year must be between 2000 and 2030")]
        public int? YearEnrolled { get; set; }

        // Admin-specific fields
        [Display(Name = "Staff ID")]
        public string? StaffId { get; set; }

        [Display(Name = "Department")]
        public string? Department { get; set; }

        // Role selection
        [Required]
        public string Role { get; set; } = "Student";
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Please enter your ID or Email")]
        [Display(Name = "Student ID or Email")]
        public string Identifier { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Student";
    }

    public class StudentDashboardViewModel
    {
        public Student Student { get; set; } = null!;
        public List<Course> AvailableCourses { get; set; } = new();
        public List<Enrollment> Enrollments { get; set; } = new();
        public int RemainingSlots { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public Admin Admin { get; set; } = null!;
        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }
        public List<Student> Students { get; set; } = new();
        public List<Course> Courses { get; set; } = new();
        public List<Enrollment> RecentEnrollments { get; set; } = new();
    }

    public class CourseFormViewModel
    {
        [Required(ErrorMessage = "Course code is required")]
        [StringLength(10)]
        [Display(Name = "Course Code")]
        public string CourseCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course name is required")]
        [StringLength(100)]
        [Display(Name = "Course Name")]
        public string CourseName { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(1, 6, ErrorMessage = "Credits must be between 1 and 6")]
        public int Credits { get; set; } = 3;

        public int? CourseId { get; set; }
    }
}
