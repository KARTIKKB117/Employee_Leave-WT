# Employee Leave Management System
### ASP.NET Core MVC | Entity Framework Core | SQLite | Bootstrap 5

---

## 📋 PROJECT OVERVIEW

A fully functional Employee Leave Management System built for college micro project.

| Feature | Details |
|---|---|
| Framework | ASP.NET Core 8 MVC |
| Database | SQLite (via EF Core) |
| Authentication | Session-based |
| UI | Bootstrap 5 + Bootstrap Icons |

---

## 👥 ROLES & CREDENTIALS

| Role | Email | Password |
|---|---|---|
| Manager | rajesh@company.com | manager123 |
| Employee | priya@company.com | emp123 |
| Employee | arun@company.com | emp123 |
| Employee | sneha@company.com | emp123 |
| Employee | farhan@company.com | emp123 |
| Employee | divya@company.com | emp123 |
| Employee | karthik@company.com | emp123 |

---

## 🚀 STEP-BY-STEP SETUP

### Step 1 — Prerequisites
- Install [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Install [Visual Studio 2022](https://visualstudio.microsoft.com/) (Community is free)
  - Include workload: **ASP.NET and web development**

### Step 2 — Open the Project
1. Open Visual Studio 2022
2. Click **File → Open → Project/Solution**
3. Navigate to the folder and select `LeaveManagementSystem.csproj`

### Step 3 — Restore NuGet Packages
In Visual Studio, go to:
**Tools → NuGet Package Manager → Package Manager Console**

Run:
```
dotnet restore
```

Or right-click the project in Solution Explorer → **Restore NuGet Packages**

### Step 4 — Run the Application
Press **F5** or click the green **Run** button.

The database (`leavemanagement.db`) will be **automatically created** on first run.
Sample data (1 Manager + 6 Employees) is also **automatically seeded**.

No migrations needed! `db.Database.EnsureCreated()` handles everything.

---

## 🏃 RUNNING VIA COMMAND LINE (Alternative)

```bash
# Navigate to project folder
cd LeaveManagementSystem

# Restore packages
dotnet restore

# Run the application
dotnet run
```

Then open your browser and go to: `https://localhost:5001` or `http://localhost:5000`

---

## 📁 PROJECT STRUCTURE

```
LeaveManagementSystem/
│
├── Controllers/
│   ├── AccountController.cs      ← Login, Logout, ForgotPassword
│   ├── EmployeeController.cs     ← Dashboard, Profile, Apply, History, Print
│   └── ManagerController.cs      ← Dashboard, View & Approve/Reject leaves
│
├── Models/
│   ├── Employee.cs               ← Employee entity
│   ├── LeaveRequest.cs           ← Leave request entity
│   └── LeaveBalance.cs           ← Leave balance entity
│
├── Data/
│   └── ApplicationDbContext.cs   ← EF Core DbContext + DB Seeder
│
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml        ← Navbar + Sidebar layout
│   ├── Account/
│   │   ├── Login.cshtml
│   │   └── ForgotPassword.cshtml
│   ├── Employee/
│   │   ├── Dashboard.cshtml
│   │   ├── Profile.cshtml
│   │   ├── ApplyLeave.cshtml
│   │   ├── LeaveHistory.cshtml
│   │   ├── LeaveBalance.cshtml
│   │   └── PrintLeave.cshtml     ← Printable leave certificate
│   └── Manager/
│       ├── Dashboard.cshtml
│       └── LeaveRequests.cshtml
│
├── appsettings.json              ← SQLite connection string
├── Program.cs                    ← App startup + DB init
└── LeaveManagementSystem.csproj  ← NuGet packages
```

---

## ✅ FEATURES CHECKLIST

### Authentication
- [x] Login with email & password
- [x] Session-based authentication
- [x] Logout
- [x] Forgot Password (reset without OTP)
- [x] Role-based redirect (Employee → Employee Dashboard, Manager → Manager Dashboard)

### Employee Features
- [x] Employee Dashboard with leave stats + progress bar
- [x] View Profile (ID, Name, Email, Department, Salary, Join Date)
- [x] Apply Leave (Type, Start Date, End Date, Half Day, Reason)
- [x] Leave History with status badges
- [x] View Leave Balance with visual chart
- [x] Print Leave Certificate (approved leaves only)

### Manager Features
- [x] Manager Dashboard with stats
- [x] View all leave requests (with employee details)
- [x] Filter by Pending / Approved / Rejected
- [x] Approve leave (updates UsedLeaves & RemainingLeaves)
- [x] Reject leave

### Validation
- [x] Cannot apply for past dates
- [x] EndDate cannot be before StartDate
- [x] Cannot apply if balance insufficient
- [x] Half Day = 0.5 days, Full Day = (End - Start) + 1
- [x] AppliedOn auto-set to DateTime.Now

---

## 🗄️ DATABASE TABLES

### Employees
| Column | Type |
|---|---|
| EmployeeId | INTEGER (PK) |
| Name | TEXT |
| Email | TEXT |
| Password | TEXT |
| Role | TEXT (Employee/Manager) |
| Department | TEXT |
| Salary | DECIMAL |
| JoinDate | DATETIME |

### LeaveRequests
| Column | Type |
|---|---|
| LeaveId | INTEGER (PK) |
| EmployeeId | INTEGER (FK) |
| LeaveType | TEXT |
| StartDate | DATETIME |
| EndDate | DATETIME |
| TotalDays | DOUBLE |
| IsHalfDay | BOOLEAN |
| Reason | TEXT |
| Status | TEXT (Pending/Approved/Rejected) |
| AppliedOn | DATETIME |

### LeaveBalances
| Column | Type |
|---|---|
| BalanceId | INTEGER (PK) |
| EmployeeId | INTEGER (FK) |
| TotalLeaves | DOUBLE |
| UsedLeaves | DOUBLE |
| RemainingLeaves | DOUBLE |

---

## 🐛 TROUBLESHOOTING

**Port conflict?**
Edit `Properties/launchSettings.json` and change the port number.

**Database not created?**
Delete `leavemanagement.db` if it exists and re-run the app.

**NuGet packages missing?**
Run `dotnet restore` in the project directory.

---

## 📝 VIVA TIPS

1. **Why SQLite?** Lightweight, file-based, no server needed — ideal for small projects.
2. **Why Session-based auth?** Simple and effective for small-scale apps without JWT complexity.
3. **EnsureCreated()** creates the schema on first run without needing migrations.
4. **TotalDays formula:** `(EndDate - StartDate).TotalDays + 1` or `0.5` for half-day.
5. **Leave Balance update:** Only happens on Approve, not on submit — prevents premature deduction.
