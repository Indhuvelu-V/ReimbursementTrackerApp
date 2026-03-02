//using ReimbursementTrackerApp;

//public class AuditLog : IComparable<AuditLog>, IEquatable<AuditLog>
//{
//    public string LogId { get; set; } = string.Empty;
//    public string UserId { get; set; } = string.Empty;
//    public string Action { get; set; } = string.Empty;
//    public DateTime Date { get; set; }

//    public User? User { get; set; }

//    // Sorting logic
//    public int CompareTo(AuditLog? other)
//    {
//        return other != null ? LogId.CompareTo(other.LogId) : 1;
//    }

//    public bool Equals(AuditLog? other)
//    {
//        return other != null && LogId == other.LogId;
//    }
//    public override bool Equals(object? obj)
//    {
//        return Equals(obj as AuditLog);
//    }
//    public override int GetHashCode()
//    {
//        return LogId.GetHashCode();
//    }

//    public override string ToString()
//    {
//        return $"LogId: {LogId}, Action: {Action}";
//    }
//}
using ReimbursementTrackerApp.Models.Enums;
using System;

namespace ReimbursementTrackerApp
{
    public class AuditLog : IComparable<AuditLog>, IEquatable<AuditLog>
    {
        public string LogId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        //public ExpenseCategoryType? CategoryName { get; set; }

        public UserRole Role { get; set; }  // ✅ Added role
        public string Action { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public User? User { get; set; }

        public int CompareTo(AuditLog? other) => other != null ? LogId.CompareTo(other.LogId) : 1;
        public bool Equals(AuditLog? other) => other != null && LogId == other.LogId;
        public override bool Equals(object? obj) => Equals(obj as AuditLog);
        public override int GetHashCode() => LogId.GetHashCode();
        public override string ToString() => $"LogId: {LogId}, Action: {Action}, Role: {Role}";
    }
}