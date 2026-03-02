using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Models.DTOs
{
    public class CreateAuditLogsResponseDto
    {
        public string LogId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public UserRole Role { get; set; }  // ✅ Added
        //public ExpenseCategoryType? CategoryName { get; set; }

        public string Action { get; set; } = string.Empty;


        public DateTime Date { get; set; }

    }
}
