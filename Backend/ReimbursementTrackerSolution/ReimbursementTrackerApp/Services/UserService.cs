//using Microsoft.EntityFrameworkCore;
//using ReimbursementTrackerApp.Contexts;
//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models;
//using ReimbursementTrackerApp.Models.DTOs;
//using ReimbursementTrackerApp.Models.Enums;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace ReimbursementTrackerApp.Services
//{
//    public class UserService : IUserService
//    {
//        private readonly ReimbursementContext _context;
//        private readonly IPasswordService _passwordService;

//        public UserService(ReimbursementContext context, IPasswordService passwordService)
//        {
//            _context = context;
//            _passwordService = passwordService;
//        }

//        // =====================================================
//        // 🔹 1️⃣ CREATE USER (Registration)
//        // =====================================================
//        public async Task<CreateUserResponseDto?> CreateUser(CreateUserRequestDto request)
//        {
//            try
//            {
//                var existingUser = await _context.Users
//                    .FirstOrDefaultAsync(u => u.UserId == request.UserId);

//                if (existingUser != null)
//                    throw new InvalidOperationException("User already exists.");

//                byte[]? hashKey;
//                var passwordHash = _passwordService.HashPassword(request.Password, null, out hashKey);

//                var user = new User
//                {
//                    UserId = request.UserId,
//                    UserName = request.UserName,
//                    Email = request.Email,
//                    Role = request.Role,           // Enum
//                    Department = request.Department, // Enum
//                    Phone = request.Phone,
//                    Password = passwordHash,
//                    PasswordHash = hashKey ?? Array.Empty<byte>()
//                };

//                _context.Users.Add(user);
//                await _context.SaveChangesAsync();

//                return new CreateUserResponseDto
//                {
//                    UserId = user.UserId,
//                    UserName = user.UserName,
//                    Role = user.Role,           // Convert enum to string for API response
//                    Department = user.Department
//                };
//            }
//            catch (DbUpdateException dbEx)
//            {
//                throw new Exception("Database error while creating user.", dbEx);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Unexpected error while creating user.", ex);
//            }
//        }

//        // =====================================================
//        // 🔹 2️⃣ GET USER BY ID (Employee Dashboard View)
//        // =====================================================
//        public async Task<CreateUserResponseDto?> GetUserById(string userId)
//        {
//            try
//            {
//                var user = await _context.Users
//                    .Include(u => u.Expenses)
//                        .ThenInclude(e => e.Category)
//                    .Include(u => u.Notifications)
//                    .FirstOrDefaultAsync(u => u.UserId == userId);

//                if (user == null)
//                    throw new KeyNotFoundException($"User {userId} not found.");

//                return new CreateUserResponseDto
//                {
//                    UserId = user.UserId,
//                    UserName = user.UserName
//                };
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error fetching user by ID.", ex);
//            }
//        }

//        // =====================================================
//        // 🔹 3️⃣ GET ALL USERS (Admin View)
//        // =====================================================
//        public async Task<IEnumerable<CreateUserResponseDto>?> GetAllUsers()
//        {
//            try
//            {
//                var users = await _context.Users.ToListAsync();

//                return users.Select(u => new CreateUserResponseDto
//                {
//                    UserId = u.UserId,
//                    UserName = u.UserName
//                }).ToList();
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error fetching all users.", ex);
//            }
//        }

//        // =====================================================
//        // 🔹 4️⃣ DELETE USER (Optional – Admin)
//        // =====================================================
//        //public async Task<bool> DeleteUser(string userId)
//        //{
//        //    try
//        //    {
//        //        var user = await _context.Users.FindAsync(userId);
//        //        if (user == null)
//        //            throw new KeyNotFoundException($"User {userId} not found.");

//        //        _context.Users.Remove(user);
//        //        await _context.SaveChangesAsync();
//        //        return true;
//        //    }
//        //    catch (DbUpdateException dbEx)
//        //    {
//        //        throw new Exception("Database error while deleting user.", dbEx);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        throw new Exception("Unexpected error while deleting user.", ex);
//        //    }
//        //}

//        // =====================================================
//        // 🔹 5️⃣ GET EMPLOYEE DASHBOARD
//        // =====================================================
//        public async Task<EmployeeDashboardDto?> GetEmployeeDashboard(string userId)
//        {
//            try
//            {
//                var user = await _context.Users
//                    .Include(u => u.Expenses)
//                        .ThenInclude(e => e.Category)
//                    .Include(u => u.Notifications)
//                    .FirstOrDefaultAsync(u => u.UserId == userId);

//                if (user == null)
//                    throw new KeyNotFoundException($"User {userId} not found.");

//                var expenses = user.Expenses ?? new List<Expense>();

//                return new EmployeeDashboardDto
//                {
//                    UserId = user.UserId,
//                    UserName = user.UserName,
//                    Department = user.Department.ToString(),

//                    TotalExpenses = expenses.Count,
//                    PendingCount = expenses.Count(e => e.Status == ExpenseStatus.Submitted),
//                    ApprovedCount = expenses.Count(e => e.Status == ExpenseStatus.Approved),
//                    PaidCount = expenses.Count(e => e.Status == ExpenseStatus.Paid),

//                    Expenses = expenses.Select(e => new CreateExpenseResponseDto
//                    {
//                        ExpenseId = e.ExpenseId,
//                        CategoryId = e.CategoryId,
//                        CategoryName = e.Category?.CategoryName.ToString() ?? "",
//                        Amount = e.Amount,
//                        ExpenseDate = e.ExpenseDate,
//                        Status = e.Status.ToString(),
//                        CanEdit = e.Status == ExpenseStatus.Draft
//                    }).ToList(),

//                    Notifications = user.Notifications?
//                        .Select(n => new CreateNotificationResponseDto
//                        {
//                            NotificationId = n.NotificationId,
//                            Message = n.Message,
//                            ReadStatus = n.ReadStatus,
//                            CreatedAt = n.CreatedAt
//                        }).ToList() ?? new List<CreateNotificationResponseDto>()
//                };
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Error fetching employee dashboard.", ex);
//            }
//        }
//    }
//}

using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Services
{
    public class UserService : IUserService
    {
        private readonly ReimbursementContext _context;
        private readonly IPasswordService _passwordService;

        public UserService(ReimbursementContext context, IPasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        // =====================================================
        // 1️⃣ CREATE USER (Registration)
        // =====================================================
        public async Task<CreateUserResponseDto?> CreateUser(CreateUserRequestDto request)

        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == request.UserId);

            if (existingUser != null)
                throw new InvalidOperationException("User already exists.");

            byte[]? hashKey;
            var passwordHash = _passwordService.HashPassword(request.Password, null, out hashKey);

            // Assign ApprovalLevel only if Manager
            //ApprovalLevel? approvalLevel = null;

            //if (request.Role == UserRole.Manager)
            //{
            //    approvalLevel = ApprovalLevel.Level1;
            //}
            ApprovalLevel? approvalLevel = null;

            switch (request.Role)
            {
                case UserRole.Manager:
                    approvalLevel = ApprovalLevel.Level1;
                    break;

                case UserRole.Finance:
                    approvalLevel = ApprovalLevel.Finance;
                    break;

                default:
                    approvalLevel = null;
                    break;
            }

            var user = new User
            {
                UserId = request.UserId,
                UserName = request.UserName,
                Email = request.Email,
                Role = request.Role,
                Department = request.Department,
                Phone = request.Phone,
                Password = passwordHash,
                PasswordHash = hashKey ?? Array.Empty<byte>(),

                Status = UserStatus.Active,
                ApprovalLevel = approvalLevel
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new CreateUserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Role = user.Role,
                Department = user.Department,
                Status = user.Status,
                ApprovalLevel = user.ApprovalLevel
            };
        }

        // =====================================================
        // 2️⃣ GET USER BY ID
        // =====================================================
        public async Task<CreateUserResponseDto?> GetUserById(string userId)
        {
            var user = await _context.Users
                .Include(u => u.Expenses)
                    .ThenInclude(e => e.Category)
                .Include(u => u.Notifications)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                throw new KeyNotFoundException($"User {userId} not found.");

            return new CreateUserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Role = user.Role,
                Department = user.Department,
                Status = user.Status,
                ApprovalLevel = user.ApprovalLevel
            };
        }

        // =====================================================
        // 3️⃣ GET ALL USERS (Admin)
        // =====================================================
        ////public async Task<IEnumerable<CreateUserResponseDto>> GetAllUsers()


        //{
        //    var users = await _context.Users.ToListAsync();

        //    return users.Select(u => new CreateUserResponseDto
        //    {
        //        UserId = u.UserId,
        //        UserName = u.UserName,
        //        Role = u.Role,
        //        Department = u.Department,
        //        Status = u.Status,
        //        ApprovalLevel = u.ApprovalLevel
        //    }).ToList();
        //}
        public async Task<PagedResponse<CreateUserResponseDto>> GetAllUsers(PaginationParams paginationParams)
        {
            try
            {
                var query = _context.Users.AsQueryable();

                // Total records before pagination
                var totalRecords = await query.CountAsync();

                // Fetch paginated users
                var users = await query
                    .OrderBy(u => u.UserId) // or UserName
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize)
                    .Select(u => new CreateUserResponseDto
                    {
                        UserId = u.UserId,
                        UserName = u.UserName,
                        Role = u.Role,
                        Department = u.Department,
                        Status = u.Status,
                        ApprovalLevel = u.ApprovalLevel
                    })
                    .ToListAsync();

                // Wrap in PagedResponse
                return new PagedResponse<CreateUserResponseDto>(
                    users,
                    totalRecords,
                    paginationParams.PageNumber,
                    paginationParams.PageSize
                );
            }
            catch (DbUpdateException dbEx)
            {
                // Database-specific exception
                throw new Exception("Database error while fetching users.", dbEx);
            }
            catch (Exception ex)
            {
                // Any other unexpected exception
                throw new Exception("Unexpected error while fetching users.", ex);
            }
        }

        // =====================================================
        // 4️⃣ GET EMPLOYEE DASHBOARD
        // =====================================================
        public async Task<EmployeeDashboardDto?> GetEmployeeDashboard(string userId)
        {
            var user = await _context.Users
                .Include(u => u.Expenses)
                    .ThenInclude(e => e.Category)
                .Include(u => u.Notifications)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                throw new KeyNotFoundException($"User {userId} not found.");

            if (user.Status != UserStatus.Active)
                throw new UnauthorizedAccessException("User account is not active.");

            var expenses = user.Expenses ?? new List<Expense>();

            return new EmployeeDashboardDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Department = user.Department.ToString(),

                TotalExpenses = expenses.Count,
                PendingCount = expenses.Count(e => e.Status == ExpenseStatus.Submitted),
                ApprovedCount = expenses.Count(e => e.Status == ExpenseStatus.Approved),
                PaidCount = expenses.Count(e => e.Status == ExpenseStatus.Paid),

                Expenses = expenses.Select(e => new CreateExpenseResponseDto
                {
                    ExpenseId = e.ExpenseId,
                    CategoryId = e.CategoryId,
                    CategoryName = e.Category?.CategoryName.ToString() ?? "",
                    Amount = e.Amount,
                    ExpenseDate = e.ExpenseDate,
                    Status = e.Status.ToString(),
                    CanEdit = e.Status == ExpenseStatus.Draft
                }).ToList(),

                Notifications = user.Notifications?
                    .Select(n => new CreateNotificationResponseDto
                    {
                        NotificationId = n.NotificationId,
                        Message = n.Message,
                        ReadStatus = n.ReadStatus,
                        CreatedAt = n.CreatedAt
                    }).ToList()
                    ?? new List<CreateNotificationResponseDto>()
            };
        }
    }
}