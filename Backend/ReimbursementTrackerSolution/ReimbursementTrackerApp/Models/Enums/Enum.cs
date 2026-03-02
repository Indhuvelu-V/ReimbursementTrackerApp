//namespace ReimbursementTrackerApp.Models.Enums
//{
//    public enum ExpenseStatus
//    {
//        Draft = 0,
//        Submitted = 1,
//        Pending=2,
//        Approved = 3,
//        Rejected = 4,
//        Paid = 5
//    }
//}
namespace ReimbursementTrackerApp.Models.Enums
{
    public enum ExpenseStatus
    {
        Draft,
        Submitted,
        Approved,
        Pending,
        Rejected,
        Paid
    }
    public enum UserRole
    {
        Admin,
        Employee,
        Manager,
        Finance
    }

    public enum DepartmentType
    {
        HR,
        IT,
        Sales,
        Marketing,
        Finance
    }

    public enum ApprovalStatus
     {
            Pending,
            Approved,
            Rejected
     }
     public enum PaymentStatusEnum
     {
        Pending,
        Paid,
        Approved
     }

    public enum ExpenseCategoryType
    {
        Travel,
        Food,
        Medical,
        OfficeSupplies
    }

    public enum UserStatus
    {
        Active,
        Inactive,
        Suspended
    }

    public enum ApprovalLevel
    {
        Level1,
        Level2,
        Finance
    }


}
