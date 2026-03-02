//using System.ComponentModel.DataAnnotations;

//namespace ReimbursementTrackerApp.Models.DTOs
//{
//    public class CreateExpenseRequestDto
//    {
//        [Required] public string UserId { get; set; } = string.Empty;
//        [Required] public string CategoryId { get; set; } = string.Empty;
//        [Required][Range(0.01, double.MaxValue)] public decimal Amount { get; set; }
//        [Required] public DateTime ExpenseDate { get; set; }
//        //public string Status { get; set; } = "Draft"; // Draft/Submitted/Approved/Rejected/Paid
//        public List<string>? DocumentUrls { get; set; } // Uploaded documents
//                                                        // Employee can edit only if status is Draft
//        public bool CanEdit(string currentStatus) => currentStatus.ToLower() == "draft";
//    }
//}
using System.ComponentModel.DataAnnotations;

namespace ReimbursementTrackerApp.Models.DTOs
{
    public class CreateExpenseRequestDto
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string CategoryId { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }
       

        [Required]
        public DateTime ExpenseDate { get; set; }

        //public List<string>? DocumentUrls { get; set; }
    }
}
