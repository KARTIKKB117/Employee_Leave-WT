using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagementSystem.Models
{
    public class LeaveRequest
    {
        [Key]
        public int LeaveId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        [Display(Name = "Leave Type")]
        public string LeaveType { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Display(Name = "Total Days")]
        public double TotalDays { get; set; }

        [Display(Name = "Half Day")]
        public bool IsHalfDay { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        // Pending, Approved, Rejected
        public string Status { get; set; } = "Pending";

        [Display(Name = "Applied On")]
        public DateTime AppliedOn { get; set; } = DateTime.Now;

        // Navigation
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}
