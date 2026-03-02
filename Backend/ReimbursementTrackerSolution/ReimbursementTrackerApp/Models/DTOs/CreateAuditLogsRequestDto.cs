using ReimbursementTrackerApp.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ReimbursementTrackerApp.Models.DTOs
{
    public class CreateAuditLogsRequestDto
    {
        [Required] public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public UserRole Role { get; set; }

        //public ExpenseCategoryType? CategoryName { get; set; }

        [Required] public string Action { get; set; } = string.Empty; // e.g., "Created Expense"
        public DateTime Date { get; set; } = DateTime.Now; // default now
    }
}
