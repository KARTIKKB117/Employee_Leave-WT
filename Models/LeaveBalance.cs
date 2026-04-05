using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagementSystem.Models
{
    public class LeaveBalance
    {
        [Key]
        public int BalanceId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Display(Name = "Total Leaves")]
        public double TotalLeaves { get; set; } = 24;

        [Display(Name = "Used Leaves")]
        public double UsedLeaves { get; set; } = 0;

        [Display(Name = "Remaining Leaves")]
        public double RemainingLeaves { get; set; } = 24;

        // Navigation
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}
