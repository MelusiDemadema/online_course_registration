using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Course_Registration_System.Data;
using Online_Course_Registration_System.Models;
using Online_Course_Registration_System.Models.ViewModels;

namespace Online_Course_Registration_System.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Auth/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // POST: /Auth/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (model.Role == "Student")
            {
                // Validate student-specific fields
                if (string.IsNullOrEmpty(model.StudentId))
                    ModelState.AddModelError("StudentId", "Student ID is required");
                if (string.IsNullOrEmpty(model.Programme))
                    ModelState.AddModelError("Programme", "Programme is required");
                if (model.YearEnrolled == null || model.YearEnrolled < 2000)
                    ModelState.AddModelError("YearEnrolled", "Valid year is required");
            }
            else if (model.Role == "Admin")
            {
                if (string.IsNullOrEmpty(model.StaffId))
                    ModelState.AddModelError("StaffId", "Staff ID is required");
            }

            if (!ModelState.IsValid)
                return View(model);

            // Check if email already exists
            bool emailExists = await _context.Students.AnyAsync(s => s.Email == model.Email) ||
                               await _context.Admins.AnyAsync(a => a.Email == model.Email);
            if (emailExists)
            {
                ModelState.AddModelError("Email", "Email is already registered");
                return View(model);
            }

            if (model.Role == "Student")
            {
                // Check if student ID exists
                if (await _context.Students.AnyAsync(s => s.StudentId == model.StudentId))
                {
                    ModelState.AddModelError("StudentId", "Student ID is already registered");
                    return View(model);
                }

                var student = new Student
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Password = model.Password,
                    StudentId = model.StudentId!,
                    Programme = model.Programme!,
                    YearEnrolled = model.YearEnrolled ?? DateTime.Now.Year
                };

                _context.Students.Add(student);
            }
            else
            {
                var admin = new Admin
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Password = model.Password,
                    StaffId = model.StaffId ?? "",
                    Department = model.Department ?? "General"
                };

                _context.Admins.Add(admin);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Registration successful! Please login.";
            return RedirectToAction("Login");
        }

        // GET: /Auth/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // POLYMORPHISM in action: We use the base User type and call GetDashboardUrl()
            User? user = null;

            if (model.Role == "Student")
            {
                user = await _context.Students
                    .FirstOrDefaultAsync(s =>
                        (s.StudentId == model.Identifier || s.Email == model.Identifier) &&
                        s.Password == model.Password);
            }
            else
            {
                user = await _context.Admins
                    .FirstOrDefaultAsync(a =>
                        (a.Email == model.Identifier || a.StaffId == model.Identifier) &&
                        a.Password == model.Password);
            }

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid credentials. Please try again.");
                return View(model);
            }

            // Store user info in session
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.GetRole()); // POLYMORPHISM
            HttpContext.Session.SetString("UserEmail", user.Email);

            // POLYMORPHISM: GetDashboardUrl() returns different URLs based on actual type
            return Redirect(user.GetDashboardUrl());
        }

        // GET: /Auth/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
