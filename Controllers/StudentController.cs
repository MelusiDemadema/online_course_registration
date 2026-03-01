using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Course_Registration_System.Data;
using Online_Course_Registration_System.Models;
using Online_Course_Registration_System.Models.ViewModels;

namespace Online_Course_Registration_System.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // Helper: check if student is logged in
        private int? GetCurrentStudentId()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Student") return null;
            return HttpContext.Session.GetInt32("UserId");
        }

        // GET: /Student/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = GetCurrentStudentId();
            if (userId == null) return RedirectToAction("Login", "Auth");

            var student = await _context.Students
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(s => s.Id == userId);

            if (student == null) return RedirectToAction("Login", "Auth");

            var enrolledCourseIds = student.Enrollments.Select(e => e.CourseId).ToList();

            var availableCourses = await _context.Courses
                .Where(c => !enrolledCourseIds.Contains(c.CourseId))
                .ToListAsync();

            var viewModel = new StudentDashboardViewModel
            {
                Student = student,
                AvailableCourses = availableCourses,
                Enrollments = student.Enrollments,
                RemainingSlots = student.GetRemainingSlots() // ENCAPSULATION
            };

            return View(viewModel);
        }

        // POST: /Student/RegisterCourse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterCourse(int courseId)
        {
            var userId = GetCurrentStudentId();
            if (userId == null) return RedirectToAction("Login", "Auth");

            var student = await _context.Students
                .Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s => s.Id == userId);

            if (student == null) return RedirectToAction("Login", "Auth");

            // ENCAPSULATION: Using the CanRegisterCourse() method
            if (!student.CanRegisterCourse())
            {
                TempData["ErrorMessage"] = "You have reached the maximum of 5 courses!";
                return RedirectToAction("Dashboard");
            }

            // Check if already enrolled
            if (student.Enrollments.Any(e => e.CourseId == courseId))
            {
                TempData["ErrorMessage"] = "You are already enrolled in this course!";
                return RedirectToAction("Dashboard");
            }

            var enrollment = new Enrollment
            {
                StudentId = student.Id,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Course registered successfully!";
            return RedirectToAction("Dashboard");
        }

        // POST: /Student/DropCourse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DropCourse(int enrollmentId)
        {
            var userId = GetCurrentStudentId();
            if (userId == null) return RedirectToAction("Login", "Auth");

            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.EnrollmentId == enrollmentId && e.StudentId == userId);

            if (enrollment != null)
            {
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Course dropped successfully!";
            }

            return RedirectToAction("Dashboard");
        }
    }
}
