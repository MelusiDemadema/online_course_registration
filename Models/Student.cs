using System.ComponentModel.DataAnnotations;

namespace Online_Course_Registration_System.Models
{
    // INHERITANCE: Student inherits from User
    public class Student : User
    {
        [Required(ErrorMessage = "Student ID is required")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Student ID must be exactly 6 digits")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Student ID must be exactly 6 digits")]
        public string StudentId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Programme is required")]
        public string Programme { get; set; } = string.Empty;

        [Required(ErrorMessage = "Year enrolled is required")]
        [Range(2000, 2030, ErrorMessage = "Year must be between 2000 and 2030")]
        public int YearEnrolled { get; set; }

        // Navigation property
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        // ENCAPSULATION: Private constant for max courses
        private const int MaxCourses = 5;

        // ENCAPSULATION: Method to check if student can register more courses
        public bool CanRegisterCourse()
        {
            return Enrollments.Count < MaxCourses;
        }

        // ENCAPSULATION: Get remaining course slots
        public int GetRemainingSlots()
        {
            return MaxCourses - Enrollments.Count;
        }

        // POLYMORPHISM: Override abstract method
        public override string GetDashboardUrl()
        {
            return "/Student/Dashboard";
        }

        // POLYMORPHISM: Override virtual method
        public override string GetRole()
        {
            return "Student";
        }

        // POLYMORPHISM: Override display info
        public override string GetDisplayInfo()
        {
            return $"{FullName} (ID: {StudentId}) - {Programme}, Year {YearEnrolled}";
        }
    }
}
