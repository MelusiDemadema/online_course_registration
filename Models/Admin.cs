using System.ComponentModel.DataAnnotations;

namespace Online_Course_Registration_System.Models
{
    // INHERITANCE: Admin inherits from User
    public class Admin : User
    {
        [Required]
        public string Department { get; set; } = "Computer Science";

        public string StaffId { get; set; } = string.Empty;

        // POLYMORPHISM: Override abstract method
        public override string GetDashboardUrl()
        {
            return "/Admin/Dashboard";
        }

        // POLYMORPHISM: Override virtual method
        public override string GetRole()
        {
            return "Admin";
        }

        // POLYMORPHISM: Override display info
        public override string GetDisplayInfo()
        {
            return $"{FullName} - {Department} Department (Admin)";
        }
    }
}
