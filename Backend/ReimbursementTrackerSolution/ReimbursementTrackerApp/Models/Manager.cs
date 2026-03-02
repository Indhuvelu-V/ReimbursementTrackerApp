////using ReimbursementTrackerApp.Models;
////using ReimbursementTrackerApp;
////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;

////namespace ReimbursementTrackerApp.Models
////{
////    public class Manager : IComparable<Manager>, IEquatable<Manager>
////    {
////        public string ManagerId { get; set; } = string.Empty;

////        public string UserId { get; set; } = string.Empty;
////        public User? User { get; set; }

////        public string Department { get; set; } = string.Empty;
////        public string? ApprovalLevel { get; set; }
////        public string? Status { get; set; }

////        public ICollection<Approval>? Approvals { get; set; }

////        public int CompareTo(Manager? other)
////        {
////            return other != null
////                ? string.Compare(ManagerId, other.ManagerId, StringComparison.Ordinal)
////                : 1;
////        }

////        // 🔹 Check equality based on ManagerId
////        public bool Equals(Manager? other)
////        {
////            return other != null && ManagerId == other.ManagerId;
////        }


////        public override bool Equals(object? obj)
////        {
////            return Equals(obj as Manager);
////        }


////        public override int GetHashCode()
////        {
////            return ManagerId.GetHashCode();
////        }


////        public override string ToString()
////        {
////            return $"Manager: {ManagerId}, Department: {Department}, Level: {ApprovalLevel}, Status: {Status}";
////        }
////    }


////}

//using ReimbursementTrackerApp;
//using ReimbursementTrackerApp.Models;

//public class Manager : IComparable<Manager>, IEquatable<Manager>
//{
//    public string UserId { get; set; } = string.Empty; // use UserId as PK
//    public User? User { get; set; }

//    public string? Department { get; set; }
//    public string? ApprovalLevel { get; set; }
//    public string? Status { get; set; }

//    public ICollection<Approval> Approvals { get; set; } = new List<Approval>();

//    public int CompareTo(Manager? other)
//    {
//        return other != null ? string.Compare(UserId, other.UserId, StringComparison.Ordinal) : 1;
//    }

//    public bool Equals(Manager? other)
//    {
//        return other != null && UserId == other.UserId;
//    }

//    public override bool Equals(object? obj)
//    {
//        return Equals(obj as Manager);
//    }

//    public override int GetHashCode()
//    {
//        return UserId.GetHashCode();
//    }
//}
