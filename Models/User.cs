using System.ComponentModel.DataAnnotations;

namespace Online_Course_Registration_System.Models
{
    // ABSTRACTION & ENCAPSULATION: Abstract base class with encapsulated properties
    public abstract class User
    {
        [Key]
        public int Id { get; set; }  // Primary key

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; } = string.Empty;

        // ABSTRACTION: Abstract method - must be implemented by derived classes
        public abstract string GetDashboardUrl();

        // POLYMORPHISM: Virtual method - can be overridden by derived classes
        public virtual string GetRole()
        {
            return "User";
        }

        // ENCAPSULATION: Method to validate password
        public bool ValidatePassword(string inputPassword)
        {
            return Password == inputPassword;
        }

        // POLYMORPHISM: Virtual method for display info
        public virtual string GetDisplayInfo()
        {
            return $"{FullName} ({GetRole()})";
        }
    }
}
