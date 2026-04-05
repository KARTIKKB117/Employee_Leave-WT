using LeaveManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Controllers
{
    public class ManagerController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ManagerController(ApplicationDbContext db)
        {
            _db = db;
        }

        private bool IsManager()
        {
            return HttpContext.Session.GetString("UserRole") == "Manager";
        }

        // GET: /Manager/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            if (!IsManager()) return RedirectToAction("Login", "Account");

            ViewBag.TotalEmployees = await _db.Employees.CountAsync(e => e.Role == "Employee");
            ViewBag.PendingLeaves = await _db.LeaveRequests.CountAsync(l => l.Status == "Pending");
            ViewBag.ApprovedLeaves = await _db.LeaveRequests.CountAsync(l => l.Status == "Approved");
            ViewBag.RejectedLeaves = await _db.LeaveRequests.CountAsync(l => l.Status == "Rejected");
            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            var recentRequests = await _db.LeaveRequests
                .Include(l => l.Employee)
                .OrderByDescending(l => l.AppliedOn)
                .Take(5)
                .ToListAsync();

            return View(recentRequests);
        }

        // GET: /Manager/LeaveRequests
        public async Task<IActionResult> LeaveRequests(string filter = "All")
        {
            if (!IsManager()) return RedirectToAction("Login", "Account");

            var query = _db.LeaveRequests.Include(l => l.Employee).AsQueryable();

            if (filter == "Pending")
                query = query.Where(l => l.Status == "Pending");
            else if (filter == "Approved")
                query = query.Where(l => l.Status == "Approved");
            else if (filter == "Rejected")
                query = query.Where(l => l.Status == "Rejected");

            var requests = await query.OrderByDescending(l => l.AppliedOn).ToListAsync();
            ViewBag.Filter = filter;
            return View(requests);
        }

        // POST: /Manager/ApproveLeave
        [HttpPost]
        public async Task<IActionResult> ApproveLeave(int leaveId)
        {
            if (!IsManager()) return RedirectToAction("Login", "Account");

            var leave = await _db.LeaveRequests.FindAsync(leaveId);
            if (leave == null || leave.Status != "Pending")
            {
                TempData["Error"] = "Leave request not found or already processed.";
                return RedirectToAction("LeaveRequests");
            }

            // Update leave request status
            leave.Status = "Approved";

            // Update leave balance
            var balance = await _db.LeaveBalances.FirstOrDefaultAsync(b => b.EmployeeId == leave.EmployeeId);
            if (balance != null)
            {
                balance.UsedLeaves += leave.TotalDays;
                balance.RemainingLeaves -= leave.TotalDays;
                if (balance.RemainingLeaves < 0) balance.RemainingLeaves = 0;
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Leave approved successfully!";
            return RedirectToAction("LeaveRequests");
        }

        // POST: /Manager/RejectLeave
        [HttpPost]
        public async Task<IActionResult> RejectLeave(int leaveId)
        {
            if (!IsManager()) return RedirectToAction("Login", "Account");

            var leave = await _db.LeaveRequests.FindAsync(leaveId);
            if (leave == null || leave.Status != "Pending")
            {
                TempData["Error"] = "Leave request not found or already processed.";
                return RedirectToAction("LeaveRequests");
            }

            leave.Status = "Rejected";
            await _db.SaveChangesAsync();

            TempData["Success"] = "Leave rejected.";
            return RedirectToAction("LeaveRequests");
        }
    }
}
