using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly ReimbursementContext _context;

        public ExpenseService(ReimbursementContext context)
        {
            _context = context;
        }

        // =====================================================
        // 🔹 CREATE EXPENSE
        // =====================================================
        public async Task<CreateExpenseResponseDto?> CreateExpense(CreateExpenseRequestDto request, string userId)
        {
            // Get category
            var category = await _context.ExpenseCategories
                .FirstOrDefaultAsync(c => c.CategoryId == request.CategoryId);

            if (category == null)
                throw new Exception("Expense category not found.");

            // Validate against max limit
            if (request.Amount > category.MaxLimit)
                throw new Exception(
                    $"Amount exceeds limit for {category.CategoryName}. Max allowed: {category.MaxLimit}");

            var expense = new Expense
            {
                ExpenseId = Guid.NewGuid().ToString(),
                UserId = userId,
                CategoryId = request.CategoryId,
                CategoryName = request.CategoryName,
                Amount = request.Amount,
                ExpenseDate = request.ExpenseDate,
                Status = ExpenseStatus.Draft
            };

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            return MapToDto(expense);
        }

        // =====================================================
        // 🔹 SUBMIT EXPENSE
        // =====================================================
        public async Task<CreateExpenseResponseDto?> SubmitExpense(string expenseId)
        {
            var expense = await _context.Expenses.FindAsync(expenseId);

            if (expense == null)
                throw new KeyNotFoundException("Expense not found.");

            if (expense.Status != ExpenseStatus.Draft)
                throw new InvalidOperationException("Only Draft expenses can be submitted.");

            expense.Status = ExpenseStatus.Submitted;

            await _context.SaveChangesAsync();

            // Return updated DTO with notification/message
            return MapToDto(expense);
        }

        // =====================================================
        // 🔹 GET EXPENSE BY ID
        // =====================================================
        public async Task<CreateExpenseResponseDto?> GetExpenseById(string expenseId, string userId, string role)
        {
            var expense = await _context.Expenses
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.ExpenseId == expenseId);

            if (expense == null)
                return null;

            if (role == "Employee" && expense.UserId != userId)
                return null;

            return MapToDto(expense);
        }

        // =====================================================
        // 🔹 GET ALL EXPENSES
        // =====================================================
    
        public async Task<PagedResponse<CreateExpenseResponseDto>> GetAllExpenses(
    string userId,
    string role,
    PaginationParams paginationParams
)
        {
            // Base query with Category included
            var query = _context.Expenses
                .Include(e => e.Category)
                .AsQueryable();

            // Filter for Employee role
            if (role == "Employee")
            {
                query = query.Where(e => e.UserId == userId);
            }

            // Total records before pagination
            var totalRecords = await query.CountAsync();

            // Apply pagination
            var expenses = await query
                .OrderByDescending(e => e.ExpenseDate) // newest first
                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize)
                .ToListAsync();

            // Map to DTO
            var expenseDtos = expenses.Select(MapToDto).ToList();

            // Wrap in PagedResponse
            return new PagedResponse<CreateExpenseResponseDto>(
                expenseDtos,
                totalRecords,
                paginationParams.PageNumber,
                paginationParams.PageSize
            );
        }

        // =====================================================
        // 🔹 HELPER: MAP ENTITY TO DTO
        // =====================================================
        private CreateExpenseResponseDto MapToDto(Expense expense)
        {
            return new CreateExpenseResponseDto
            {
                ExpenseId = expense.ExpenseId,
                CategoryId = expense.CategoryId,
                CategoryName = expense.Category?.CategoryName.ToString() ?? expense.CategoryName,
                Amount = expense.Amount,
                ExpenseDate = expense.ExpenseDate,
                Status = expense.Status.ToString(),
                CanEdit = expense.Status == ExpenseStatus.Draft,

                // System-generated messages
                Message = expense.Status switch
                {
                    ExpenseStatus.Draft => "Expense created successfully.",
                    ExpenseStatus.Submitted => "Expense submitted successfully.",
                    ExpenseStatus.Approved => "Expense approved by manager.",
                    ExpenseStatus.Rejected => "Expense rejected by manager.",
                    ExpenseStatus.Paid => "Expense paid by finance.",
                    _ => ""
                },

                NotificationMessage = expense.Status switch
                {
                    ExpenseStatus.Draft => "Expense is in Draft status.",
                    ExpenseStatus.Submitted => $"Your expense {expense.ExpenseId} has been submitted.",
                    ExpenseStatus.Approved => $"Your expense {expense.ExpenseId} has been approved.",
                    ExpenseStatus.Rejected => $"Your expense {expense.ExpenseId} has been rejected.",
                    ExpenseStatus.Paid => $"Your expense {expense.ExpenseId} has been paid.",
                    _ => null
                }
            };
        }
    }
}