using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public EmployeeController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Helper: check login and role
        private bool IsEmployee()
        {
            return HttpContext.Session.GetString("UserRole") == "Employee";
        }

        private int GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 0;
        }

        // GET: /Employee/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            if (!IsEmployee()) return RedirectToAction("Login", "Account");

            int id = GetUserId();
            var balance = await _db.LeaveBalances.FirstOrDefaultAsync(b => b.EmployeeId == id);
            var recentLeaves = await _db.LeaveRequests
                .Where(l => l.EmployeeId == id)
                .OrderByDescending(l => l.AppliedOn)
                .Take(5)
                .ToListAsync();

            ViewBag.Balance = balance;
            ViewBag.RecentLeaves = recentLeaves;
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View();
        }

        // GET: /Employee/Profile
        public async Task<IActionResult> Profile()
        {
            if (!IsEmployee()) return RedirectToAction("Login", "Account");

            int id = GetUserId();
            var emp = await _db.Employees.FindAsync(id);
            return View(emp);
        }

        // GET: /Employee/ApplyLeave
        [HttpGet]
        public async Task<IActionResult> ApplyLeave()
        {
            if (!IsEmployee()) return RedirectToAction("Login", "Account");

            int id = GetUserId();
            var balance = await _db.LeaveBalances.FirstOrDefaultAsync(b => b.EmployeeId == id);
            ViewBag.Balance = balance;
            return View();
        }

        // POST: /Employee/ApplyLeave
        [HttpPost]
        public async Task<IActionResult> ApplyLeave(LeaveRequest model)
        {
            if (!IsEmployee()) return RedirectToAction("Login", "Account");

            int id = GetUserId();
            var balance = await _db.LeaveBalances.FirstOrDefaultAsync(b => b.EmployeeId == id);
            ViewBag.Balance = balance;

            // --- Validation ---
            if (model.StartDate < DateTime.Today)
            {
                ViewBag.Error = "Cannot apply leave for past dates.";
                return View(model);
            }

            // Determine half-day from posted form (safer than relying solely on model binder)
            bool isHalfDay = false;
            if (Request?.Form != null && Request.Form.ContainsKey("IsHalfDay"))
            {
                var vals = Request.Form["IsHalfDay"];
                foreach (var vv in vals)
                {
                    var s = vv?.ToString().Trim().ToLower();
                    if (s == "true" || s == "on" || s == "1")
                    {
                        isHalfDay = true;
                        break;
                    }
                }
            }

            // If half day selected, ensure end date matches start date before validating dates
            if (isHalfDay)
            {
                model.EndDate = model.StartDate;
                model.IsHalfDay = true;
            }
            else
            {
                model.IsHalfDay = false;
            }

            if (model.EndDate < model.StartDate)
            {
                ViewBag.Error = "End date cannot be before start date.";
                return View(model);
            }

            // Calculate total days
            double totalDays = isHalfDay
                ? 0.5
                : (model.EndDate - model.StartDate).TotalDays + 1;

            if (balance != null && totalDays > balance.RemainingLeaves)
            {
                ViewBag.Error = $"Insufficient leave balance. You have {balance.RemainingLeaves} days remaining.";
                return View(model);
            }

            // Save leave request
            model.EmployeeId = id;
            model.TotalDays = totalDays;
            model.Status = "Pending";
            model.AppliedOn = DateTime.Now;

            _db.LeaveRequests.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Leave application submitted successfully!";
            return RedirectToAction("LeaveHistory");
        }

        // GET: /Employee/LeaveHistory
        public async Task<IActionResult> LeaveHistory()
        {
            if (!IsEmployee()) return RedirectToAction("Login", "Account");

            int id = GetUserId();
            var leaves = await _db.LeaveRequests
                .Where(l => l.EmployeeId == id)
                .OrderByDescending(l => l.AppliedOn)
                .ToListAsync();

            return View(leaves);
        }

        // GET: /Employee/LeaveBalance
        public async Task<IActionResult> LeaveBalance()
        {
            if (!IsEmployee()) return RedirectToAction("Login", "Account");

            int id = GetUserId();
            var balance = await _db.LeaveBalances.FirstOrDefaultAsync(b => b.EmployeeId == id);
            return View(balance);
        }

        // GET: /Employee/PrintLeave/5
        public async Task<IActionResult> PrintLeave(int id)
        {
            if (!IsEmployee()) return RedirectToAction("Login", "Account");

            int userId = GetUserId();
            var leave = await _db.LeaveRequests
                .Include(l => l.Employee)
                .FirstOrDefaultAsync(l => l.LeaveId == id && l.EmployeeId == userId && l.Status == "Approved");

            if (leave == null)
            {
                TempData["Error"] = "Leave certificate not found or not yet approved.";
                return RedirectToAction("LeaveHistory");
            }

            return View(leave);
        }
    }
}
