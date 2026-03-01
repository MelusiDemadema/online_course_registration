using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Course_Registration_System.Data;
using Online_Course_Registration_System.Models;
using Online_Course_Registration_System.Models.ViewModels;

namespace Online_Course_Registration_System.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // Helper: check if admin is logged in
        private int? GetCurrentAdminId()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin") return null;
            return HttpContext.Session.GetInt32("UserId");
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var adminId = GetCurrentAdminId();
            if (adminId == null) return RedirectToAction("Login", "Auth");

            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Id == adminId);
            if (admin == null) return RedirectToAction("Login", "Auth");

            var viewModel = new AdminDashboardViewModel
            {
                Admin = admin,
                TotalStudents = await _context.Students.CountAsync(),
                TotalCourses = await _context.Courses.CountAsync(),
                TotalEnrollments = await _context.Enrollments.CountAsync(),
                Students = await _context.Students
                    .Include(s => s.Enrollments)
                        .ThenInclude(e => e.Course)
                    .ToListAsync(),
                Courses = await _context.Courses
                    .Include(c => c.Enrollments)
                    .ToListAsync(),
                RecentEnrollments = await _context.Enrollments
                    .Include(e => e.Student)
                    .Include(e => e.Course)
                    .OrderByDescending(e => e.EnrollmentDate)
                    .Take(10)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // GET: /Admin/CreateCourse
        [HttpGet]
        public IActionResult CreateCourse()
        {
            if (GetCurrentAdminId() == null) return RedirectToAction("Login", "Auth");
            return View(new CourseFormViewModel());
        }

        // POST: /Admin/CreateCourse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(CourseFormViewModel model)
        {
            if (GetCurrentAdminId() == null) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
                return View(model);

            if (await _context.Courses.AnyAsync(c => c.CourseCode == model.CourseCode))
            {
                ModelState.AddModelError("CourseCode", "Course code already exists");
                return View(model);
            }

            var course = new Course
            {
                CourseCode = model.CourseCode,
                CourseName = model.CourseName,
                Description = model.Description,
                Credits = model.Credits
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Course created successfully!";
            return RedirectToAction("Dashboard");
        }

        // GET: /Admin/EditCourse/5
        [HttpGet]
        public async Task<IActionResult> EditCourse(int id)
        {
            if (GetCurrentAdminId() == null) return RedirectToAction("Login", "Auth");

            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            var model = new CourseFormViewModel
            {
                CourseId = course.CourseId,
                CourseCode = course.CourseCode,
                CourseName = course.CourseName,
                Description = course.Description,
                Credits = course.Credits
            };

            return View(model);
        }

        // POST: /Admin/EditCourse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCourse(CourseFormViewModel model)
        {
            if (GetCurrentAdminId() == null) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
                return View(model);

            var course = await _context.Courses.FindAsync(model.CourseId);
            if (course == null) return NotFound();

            course.CourseCode = model.CourseCode;
            course.CourseName = model.CourseName;
            course.Description = model.Description;
            course.Credits = model.Credits;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Course updated successfully!";
            return RedirectToAction("Dashboard");
        }

        // POST: /Admin/DeleteCourse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            if (GetCurrentAdminId() == null) return RedirectToAction("Login", "Auth");

            var course = await _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Course deleted successfully!";
            }

            return RedirectToAction("Dashboard");
        }

        // GET: /Admin/Students
        public async Task<IActionResult> Students()
        {
            if (GetCurrentAdminId() == null) return RedirectToAction("Login", "Auth");

            var students = await _context.Students
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .ToListAsync();

            return View(students);
        }

        // POST: /Admin/DeleteStudent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            if (GetCurrentAdminId() == null) return RedirectToAction("Login", "Auth");

            var student = await _context.Students
                .Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Student removed successfully!";
            }

            return RedirectToAction("Dashboard");
        }
    }
}
