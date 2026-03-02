//using ReimbursementModelsLibrary;
//using ReimbursementTrackerApp;
//using ReimbursementTrackerApp.Models;

//public class Expense : IComparable<Expense>, IEquatable<Expense>
//{
//    public string ExpenseId { get; set; } = string.Empty;

//    public string UserId { get; set; }= string.Empty;
//    public string CategoryId { get; set; } = string.Empty;

//    public decimal Amount { get; set; }
//    public DateTime ExpenseDate { get; set; }
//    public string Status { get; set; } = string.Empty;

//    public User? User { get; set; }
//    public ExpenseCategory? Category { get; set; }
//    public ICollection<Approval>? Approvals { get; set; }
//    public ICollection<Payment>? Payments { get; set; }

//    // Sorting logic
//    public int CompareTo(Expense? other)
//    {
//        return other != null
//            ? ExpenseId.CompareTo(other.ExpenseId)
//            : 1;
//    }

//    // Type-safe equality
//    public bool Equals(Expense? other)
//    {
//        return other != null && ExpenseId == other.ExpenseId;
//    }

//    // Override object.Equals
//    public override bool Equals(object? obj)
//    {
//        return Equals(obj as Expense);
//    }

//    // Override GetHashCode
//    public override int GetHashCode()
//    {
//        return ExpenseId.GetHashCode();
//    }

//    public override string ToString()
//    {
//        return $"ExpenseId: {ExpenseId}, Amount: {Amount}, Status: {Status}";
//    }
//}

using ReimbursementTrackerApp;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Enums;

public class Expense
{
    public string ExpenseId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }

    // ✅ Use enum
    public ExpenseStatus Status { get; set; } = ExpenseStatus.Draft;

    public User? User { get; set; }
    public ExpenseCategory? Category { get; set; }
    public ICollection<Approval>? Approvals { get; set; }
    public ICollection<Payment>? Payments { get; set; }
}
//using System;
//using System.Collections.Generic;
//using ReimbursementTrackerApp.Models.Enums;

//namespace ReimbursementTrackerApp.Models
//{
//    public class Expense : IComparable<Expense>, IEquatable<Expense>
//    {
//        public string ExpenseId { get; set; } = string.Empty;
//        public string UserId { get; set; } = string.Empty;
//        public string CategoryId { get; set; } = string.Empty;

//        public decimal Amount { get; set; }
//        public DateTime ExpenseDate { get; set; }
//        public ExpenseStatus Status { get; set; } = ExpenseStatus.Draft;

//        public User? User { get; set; }
//        public ExpenseCategory? Category { get; set; }
//        public ICollection<Approval>? Approvals { get; set; }
//        public ICollection<Payment>? Payments { get; set; }

//        public int CompareTo(Expense? other) => other != null ? ExpenseId.CompareTo(other.ExpenseId) : 1;
//        public bool Equals(Expense? other) => other != null && ExpenseId == other.ExpenseId;
//        public override bool Equals(object? obj) => Equals(obj as Expense);
//        public override int GetHashCode() => ExpenseId.GetHashCode();
//        public override string ToString() => $"ExpenseId: {ExpenseId}, Amount: {Amount}, Status: {Status}";
//    }
//}