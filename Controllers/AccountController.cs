using LeaveManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            // Redirect if already logged in
            if (HttpContext.Session.GetString("UserEmail") != null)
            {
                string role = HttpContext.Session.GetString("UserRole") ?? "";
                return role == "Manager"
                    ? RedirectToAction("Dashboard", "Manager")
                    : RedirectToAction("Dashboard", "Employee");
            }
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Please enter email and password.";
                return View();
            }

            var user = await _db.Employees
                .FirstOrDefaultAsync(e => e.Email == email && e.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            // Set session values
            HttpContext.Session.SetInt32("UserId", user.EmployeeId);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);

            return user.Role == "Manager"
                ? RedirectToAction("Dashboard", "Manager")
                : RedirectToAction("Dashboard", "Employee");
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // GET: /Account/ForgotPassword
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: /Account/ForgotPassword
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(newPassword))
            {
                ViewBag.Error = "All fields are required.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            var user = await _db.Employees.FirstOrDefaultAsync(e => e.Email == email);
            if (user == null)
            {
                ViewBag.Error = "No account found with this email.";
                return View();
            }

            user.Password = newPassword;
            await _db.SaveChangesAsync();

            ViewBag.Success = "Password reset successful! You can now login.";
            return View();
        }
    }
}
