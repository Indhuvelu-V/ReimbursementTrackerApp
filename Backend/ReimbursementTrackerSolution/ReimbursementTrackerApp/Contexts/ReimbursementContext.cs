using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Enums;
using System;


namespace ReimbursementTrackerApp.Contexts
{
    public class ReimbursementContext : DbContext
    {
        public ReimbursementContext(DbContextOptions<ReimbursementContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Expense> Expenses { get; set; } = null!;
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; } = null!;
        public DbSet<Policy> Policies { get; set; } = null!;
        public DbSet<Approval> Approvals { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Relationships (your existing code) ----
            modelBuilder.Entity<Expense>()
              .Property(e => e.Status)
              .HasConversion<string>() // store enum as string in DB
              .IsRequired();

            // Configure ExpenseCategory.CategoryName enum as string
            modelBuilder.Entity<ExpenseCategory>()
                .Property(c => c.CategoryName)
                .HasConversion<string>(); // <-- this line stores enum as string

            modelBuilder.Entity<Approval>()
               .Property(a => a.Status)
               .HasConversion<string>();

            modelBuilder.Entity<Payment>()
               .Property(p => p.PaymentStatus)
               .HasConversion<string>();

            // Store Role and Department as strings
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            modelBuilder.Entity<User>()
                .Property(u => u.Department)
                .HasConversion<string>();
            modelBuilder.Entity<User>()
                .Property(u => u.Status)
                .HasConversion<string>();

            modelBuilder.Entity<User>()
                .Property(u => u.ApprovalLevel)
                .HasConversion<string>();

            modelBuilder.Entity<AuditLog>()
                .Property(a => a.Role)
                .HasConversion<string>();

            modelBuilder.Entity<Notification>()
                .Property(n => n.SenderRole)
                .HasDefaultValue("Manager");





            //// Seed some categories as string-backed enums
            //modelBuilder.Entity<ExpenseCategory>().HasData(
            //    new ExpenseCategory { CategoryId = "C1", CategoryName = ExpenseCategoryType.Travel, MaxLimit = 5000 },
            //    new ExpenseCategory { CategoryId = "C2", CategoryName = ExpenseCategoryType.Food, MaxLimit = 1000 },
            //    new ExpenseCategory { CategoryId = "C3", CategoryName = ExpenseCategoryType.Medical, MaxLimit = 10000 },
            //    new ExpenseCategory { CategoryId = "C4", CategoryName = ExpenseCategoryType.OfficeSupplies, MaxLimit = 3000 }
            //);
            // Users
            modelBuilder.Entity<User>()
                .HasKey(u => u.UserId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Expenses)
                .WithOne(e => e.User)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Approvals)
                .WithOne(a => a.Manager)
                .HasForeignKey(a => a.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Notifications)
                .WithOne(n => n.User)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Payments)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.AuditLogs)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Expenses
            modelBuilder.Entity<Expense>().HasKey(e => e.ExpenseId);
            modelBuilder.Entity<Expense>()
                .HasMany(e => e.Approvals)
                .WithOne(a => a.Expense)
                .HasForeignKey(a => a.ExpenseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Expense>()
                .HasMany(e => e.Payments)
                .WithOne(p => p.Expense)
                .HasForeignKey(p => p.ExpenseId)
                .OnDelete(DeleteBehavior.Cascade);

            // ExpenseCategory
            modelBuilder.Entity<ExpenseCategory>().HasKey(c => c.CategoryId);
            modelBuilder.Entity<ExpenseCategory>()
                .HasMany(c => c.Expenses)
                .WithOne(e => e.Category)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExpenseCategory>()
                .HasMany(c => c.Policies)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Policies
            modelBuilder.Entity<Policy>().HasKey(p => p.PolicyId);

            // Approvals
            modelBuilder.Entity<Approval>().HasKey(a => a.ApprovalId);

            // Payments
            modelBuilder.Entity<Payment>().HasKey(p => p.PaymentId);

            // Notifications
            modelBuilder.Entity<Notification>().HasKey(n => n.NotificationId);

            // AuditLogs
            modelBuilder.Entity<AuditLog>().HasKey(a => a.LogId);

            // ---- Decimal precision for financial values ----
            modelBuilder.Entity<ExpenseCategory>()
                .Property(c => c.MaxLimit)
                .HasPrecision(18, 2);

            //modelBuilder.Entity<Policy>()
            //    .Property(p => p.MaxAmount)
            //    .HasPrecision(18, 2);

            modelBuilder.Entity<Expense>()
                .Property(e => e.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.AmountPaid)
                .HasPrecision(18, 2);

            // ---- Seed Data ----

            // Users

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = "U1",
                    UserName = "Alice Employee",
                    Email = "alice@example.com",
                    Role = UserRole.Employee,       // Enum
                    Department = DepartmentType.IT, // Enum
                    Phone = "1234567890"
                },
                new User
                {
                    UserId = "U2",
                    UserName = "Bob Manager",
                    Email = "bob@example.com",
                    Role = UserRole.Manager,        // Enum
                    Department = DepartmentType.IT, // Enum
                    Phone = "2345678901"
                },
                new User
                {
                    UserId = "U3",
                    UserName = "Charlie Finance",
                    Email = "charlie@example.com",
                    Role = UserRole.Finance,        // Enum
                    Department = DepartmentType.Finance, // Enum
                    Phone = "3456789012"
                }
            );

            //// Expense Categories
            //modelBuilder.Entity<ExpenseCategory>().HasData(
            //    new ExpenseCategory { CategoryId = "C1", CategoryName = "Travel", MaxLimit = 1000 },
            //    new ExpenseCategory { CategoryId = "C2", CategoryName = "Meals", MaxLimit = 200 }
            //);
            // Expense Categories
            modelBuilder.Entity<ExpenseCategory>().HasData(
                new ExpenseCategory
                {
                    CategoryId = "C1",
                    CategoryName = ExpenseCategoryType.Travel,
                    MaxLimit = 5000
                },
                new ExpenseCategory
                {
                    CategoryId = "C2",
                    CategoryName = ExpenseCategoryType.Food,
                    MaxLimit = 1000
                },
                new ExpenseCategory
                {
                    CategoryId = "C3",
                    CategoryName = ExpenseCategoryType.Medical,
                    MaxLimit = 10000
                },
                new ExpenseCategory
                {
                    CategoryId = "C4",
                    CategoryName = ExpenseCategoryType.OfficeSupplies,
                    MaxLimit = 3000
                }
            );

            // Policies
            modelBuilder.Entity<Policy>().HasData(
                new Policy { PolicyId = "P1", CategoryId = "C1", Description = "Travel reimbursement policy",CategoryName= "Travel" },
                new Policy { PolicyId = "P2", CategoryId = "C2", Description = "Food reimbursement policy", CategoryName= "Food" },
                new Policy { PolicyId = "P3", CategoryId = "C3", Description = "Medical reimbursement policy" , CategoryName = "Medical" },
                new Policy { PolicyId = "P4", CategoryId = "C4", Description = "OfficeSupplies reimbursement policy", CategoryName = "OfficeSupplies" }
            );

            // Expenses
            modelBuilder.Entity<Expense>().HasData(
                new Expense
                {
                    ExpenseId = "E1",
                    UserId = "U1",
                    CategoryId = "C1",
                    Amount = 500,
                    ExpenseDate = DateTime.Today.AddDays(-5),
                    Status = ExpenseStatus.Approved // ✅ Use enum, not string
                },
                new Expense
                {
                    ExpenseId = "E2",
                    UserId = "U1",
                    CategoryId = "C2",
                    Amount = 50,
                    ExpenseDate = DateTime.Today.AddDays(-2),
                    Status = ExpenseStatus.Draft // Or Draft,
                }
            );



            //// Expenses
            //modelBuilder.Entity<Expense>().HasData(
            //    new Expense
            //    {
            //        ExpenseId = "E1",
            //        UserId = "U1",
            //        CategoryId = "C1",
            //        Amount = 500,
            //        ExpenseDate = DateTime.Today.AddDays(-5),
            //        Status = "Approved"
            //    },
            //    new Expense
            //    {
            //        ExpenseId = "E2",
            //        UserId = "U1",
            //        CategoryId = "C2",
            //        Amount = 50,
            //        ExpenseDate = DateTime.Today.AddDays(-2),
            //        Status = "Pending"
            //    }
            //);
            //Approval
           modelBuilder.Entity<Approval>().HasData(
           new Approval
           {
               ApprovalId = "A1",
               ExpenseId = "E1",
               ManagerId = "U2",
               Level = "Level1",
               Status = ApprovalStatus.Approved, // ✅ enum
               Comments = "Approved quickly",
               ApprovedAt = DateTime.Now
           },
           new Approval
           {
               ApprovalId = "A2",
               ExpenseId = "E2",
               ManagerId = "U2",
               Level = "Level1",
               Status = ApprovalStatus.Pending, // ✅ enum
               Comments = "",
               ApprovedAt = null
           }
       );

            // Payments
            modelBuilder.Entity<Payment>().HasData(
                new Payment
                {
                    PaymentId = "PAY1",
                    ExpenseId = "E1",
                    UserId = "U1",
                    AmountPaid = 500,
                    PaymentStatus = PaymentStatusEnum.Paid,
                    PaymentDate = DateTime.Today,
                    PaymentMode = "BankTransfer",
                    ReferenceNo = "TRX-12345"
                }
            );

            // Notifications
            modelBuilder.Entity<Notification>().HasData(
                new Notification
                {
                    NotificationId = "N1",
                    UserId = "U1",
                    Message = "Your expense E1 has been approved and paid.",
                    ReadStatus = "Unread"
                }
            );

            // Audit Logs
            modelBuilder.Entity<AuditLog>().HasData(
                new AuditLog
                {
                    LogId = "L1",
                    UserId = "U2",
                   
                    Action = "Approved expense E1",
                    Date = DateTime.Now
                }
            );
        }

    }
}

         