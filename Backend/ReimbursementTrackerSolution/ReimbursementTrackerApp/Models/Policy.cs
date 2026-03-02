//using ReimbursementTrackerApp.Models;
//using System;
//using System.Collections.Generic;

//namespace ReimbursementTrackerApp.Models
//{
//    public class Policy : IComparable<Policy>, IEquatable<Policy>
//    {
//        public string PolicyId { get; set; } = string.Empty;
//        public string CategoryId { get; set; } = string.Empty;
//        public decimal MaxAmount { get; set; }
//        public string Description { get; set; } = string.Empty;

//        public ExpenseCategory? Category { get; set; }

//        // Sorting logic
//        public int CompareTo(Policy? other)
//        {
//            return other != null ? PolicyId.CompareTo(other.PolicyId) : 1;
//        }

//        // Type-safe equality
//        public bool Equals(Policy? other)
//        {
//            return other != null && PolicyId == other.PolicyId;
//        }

//        // Override object.Equals
//        public override bool Equals(object? obj)
//        {
//            return Equals(obj as Policy);
//        }

//        // Override GetHashCode (important for hash collections)
//        public override int GetHashCode()
//        {
//            return PolicyId.GetHashCode();
//        }

//        public override string ToString()
//        {
//            return $"PolicyId: {PolicyId}, MaxAmount: {MaxAmount}";
//        }
//    }
//}
using System;

namespace ReimbursementTrackerApp.Models
{
    public class Policy : IComparable<Policy>, IEquatable<Policy>
    {
        public string PolicyId { get; set; } = string.Empty;
        public string CategoryId { get; set; } = string.Empty;
        //public decimal MaxAmount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;


        public ExpenseCategory? Category { get; set; }

        public int CompareTo(Policy? other) => other != null ? PolicyId.CompareTo(other.PolicyId) : 1;
        public bool Equals(Policy? other) => other != null && PolicyId == other.PolicyId;
        public override bool Equals(object? obj) => Equals(obj as Policy);
        public override int GetHashCode() => PolicyId.GetHashCode();
        //public override string ToString() => $"PolicyId: {PolicyId}, MaxAmount: {MaxAmount}";
        public override string ToString() => $"PolicyId: {PolicyId}";
    }
}