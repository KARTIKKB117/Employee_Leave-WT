using LeaveManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<LeaveBalance> LeaveBalances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // One-to-one: Employee -> LeaveBalance
            modelBuilder.Entity<LeaveBalance>()
                .HasOne(lb => lb.Employee)
                .WithOne(e => e.LeaveBalance)
                .HasForeignKey<LeaveBalance>(lb => lb.EmployeeId);

            // One-to-many: Employee -> LeaveRequests
            modelBuilder.Entity<LeaveRequest>()
                .HasOne(lr => lr.Employee)
                .WithMany(e => e.LeaveRequests)
                .HasForeignKey(lr => lr.EmployeeId);
        }
    }

    // -------------------------------------------------------
    // Database Seeder - inserts sample data on first run
    // -------------------------------------------------------
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext db)
        {
            // Only seed if empty
            if (db.Employees.Any()) return;

            var employees = new List<Employee>
            {
                // Manager
                new Employee
                {
                    Name = "Rajesh Kumar",
                    Email = "rajesh@company.com",
                    Password = "manager123",
                    Role = "Manager",
                    Department = "Administration",
                    Salary = 85000,
                    JoinDate = new DateTime(2018, 3, 15)
                },
                // Employees
                new Employee
                {
                    Name = "Priya Sharma",
                    Email = "priya@company.com",
                    Password = "emp123",
                    Role = "Employee",
                    Department = "Human Resources",
                    Salary = 42000,
                    JoinDate = new DateTime(2020, 6, 1)
                },
                new Employee
                {
                    Name = "Arun Patel",
                    Email = "arun@company.com",
                    Password = "emp123",
                    Role = "Employee",
                    Department = "Information Technology",
                    Salary = 56000,
                    JoinDate = new DateTime(2019, 11, 20)
                },
                new Employee
                {
                    Name = "Sneha Nair",
                    Email = "sneha@company.com",
                    Password = "emp123",
                    Role = "Employee",
                    Department = "Finance",
                    Salary = 48000,
                    JoinDate = new DateTime(2021, 2, 10)
                },
                new Employee
                {
                    Name = "Mohammed Farhan",
                    Email = "farhan@company.com",
                    Password = "emp123",
                    Role = "Employee",
                    Department = "Marketing",
                    Salary = 44000,
                    JoinDate = new DateTime(2022, 7, 5)
                },
                new Employee
                {
                    Name = "Divya Menon",
                    Email = "divya@company.com",
                    Password = "emp123",
                    Role = "Employee",
                    Department = "Operations",
                    Salary = 39000,
                    JoinDate = new DateTime(2023, 1, 15)
                },
                new Employee
                {
                    Name = "Karthik Reddy",
                    Email = "karthik@company.com",
                    Password = "emp123",
                    Role = "Employee",
                    Department = "Information Technology",
                    Salary = 62000,
                    JoinDate = new DateTime(2020, 9, 3)
                }
            };

            db.Employees.AddRange(employees);
            db.SaveChanges();

            // Create leave balances for all employees
            var balances = employees.Select(e => new LeaveBalance
            {
                EmployeeId = e.EmployeeId,
                TotalLeaves = 24,
                UsedLeaves = 0,
                RemainingLeaves = 24
            }).ToList();

            db.LeaveBalances.AddRange(balances);
            db.SaveChanges();
        }
    }
}
