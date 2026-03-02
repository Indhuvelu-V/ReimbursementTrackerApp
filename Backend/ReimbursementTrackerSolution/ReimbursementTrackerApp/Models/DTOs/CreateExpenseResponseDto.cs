//using System.ComponentModel.DataAnnotations;

//namespace ReimbursementTrackerApp.Models.DTOs
//{
//    public class CreateExpenseResponseDto
//    {



//        public string ExpenseId { get; set; } = string.Empty;

//        public string UserName { get; set; } = string.Empty;
//        public string CategoryId { get; set; } = string.Empty;
//        public string CategoryName { get; set; } = string.Empty;
//        public decimal Amount { get; set; }
//        public DateTime ExpenseDate { get; set; }
//        public string Status { get; set; } = string.Empty;
//        // Notifications for employee
//        public string? NotificationMessage { get; set; } = null;

//        // Business rule: Employee cannot modify after submission
//        public bool CanEdit => Status.ToLower() == "draft";


//    }
//}
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Models.DTOs
{
    public class CreateExpenseResponseDto
    {
        public string ExpenseId { get; set; } = string.Empty;

        //public string UserName { get; set; } = string.Empty;

        public string CategoryId { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; }
        public string? NotificationMessage { get; set; } = null;

        public string Status { get; set; } = string.Empty;
       

        // System-generated message (success or rejection reason)
        public string Message { get; set; } = string.Empty;

        // UI helper
        // Can edit only if Draft
        //public bool CanEdit => Status == ExpenseStatus.Draft.ToString();
        public bool CanEdit { get; set; } // true if Draft
    }
}



   


