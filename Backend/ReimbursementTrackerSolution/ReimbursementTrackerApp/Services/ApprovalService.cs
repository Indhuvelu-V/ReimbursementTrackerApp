
using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Services
{
    public class ApprovalService : IApprovalService
    {
        private readonly ReimbursementContext _context;
        private readonly INotificationService _notificationService;

        public ApprovalService(ReimbursementContext context,
                               INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        // ======================================================
        // 1️⃣ MANAGER APPROVAL / REJECTION
        // ======================================================
        public async Task<CreateApprovalResponseDto?> ManagerApproval(CreateApprovalRequestDto request)
        {
            var expense = await _context.Expenses
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.ExpenseId == request.ExpenseId);

            if (expense == null)
                throw new KeyNotFoundException($"Expense {request.ExpenseId} not found.");

            if (expense.Status != ExpenseStatus.Submitted)
                throw new InvalidOperationException("Expense must be in Submitted state.");

            var approval = new Approval
            {
                ApprovalId = Guid.NewGuid().ToString(),
                ExpenseId = expense.ExpenseId,
                ManagerId = request.ManagerId,
                Level = "Manager",
                Comments = request.Comments,
                ApprovedAt = DateTime.Now
            };

            string notificationMessage;

            if (request.Status.Equals("approved", StringComparison.OrdinalIgnoreCase))
            {
                approval.Status = ApprovalStatus.Approved;
                expense.Status = ExpenseStatus.Approved;
                notificationMessage = $"Your expense {expense.ExpenseId} has been APPROVED by Manager. Comments: {request.Comments}";
            }
            else if (request.Status.Equals("rejected", StringComparison.OrdinalIgnoreCase))
            {
                approval.Status = ApprovalStatus.Rejected;
                expense.Status = ExpenseStatus.Rejected;
                notificationMessage = $"Your expense {expense.ExpenseId} has been REJECTED by Manager. Comments: {request.Comments}";
            }
            else
            {
                throw new ArgumentException("Invalid status. Must be 'approved' or 'rejected'.");
            }

            // Add approval
            _context.Approvals.Add(approval);
            await _context.SaveChangesAsync();

            // Fetch manager user info
            var managerUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == request.ManagerId);

            // 🔔 Auto-create notification
            await _notificationService.CreateNotification(new CreateNotificationRequestDto
            {
                UserId = expense.UserId,
                Message = notificationMessage
            });

            return new CreateApprovalResponseDto
            {
                ApprovalId = approval.ApprovalId,
                ExpenseId = expense.ExpenseId,
                Status = approval.Status.ToString(),
                Comments = approval.Comments,
                Level = approval.Level,
                ApprovedAt = approval.ApprovedAt,
                ApproverName = managerUser?.UserName ?? ""
            };
        }
     

        // ======================================================
        // 2️⃣ FINANCE APPROVAL (PAYMENT STAGE)
        // ======================================================
       
        public async Task<CreateApprovalResponseDto?> FinanceApproval(string expenseId, string financeId)
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.ExpenseId == expenseId);

            if (expense == null)
                throw new KeyNotFoundException($"Expense {expenseId} not found.");

            if (expense.Status != ExpenseStatus.Approved)
                throw new InvalidOperationException("Manager approval required before finance approval.");

            var approval = new Approval
            {
                ApprovalId = Guid.NewGuid().ToString(),
                ExpenseId = expense.ExpenseId,
                ManagerId = financeId, // storing finance ID here
                Level = "Finance",
                Status = ApprovalStatus.Approved,
                Comments = "Payment Approved by Finance",
                ApprovedAt = DateTime.Now
            };

            expense.Status = ExpenseStatus.Paid;

            _context.Approvals.Add(approval);
            await _context.SaveChangesAsync();

            var financeUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == financeId);

            return new CreateApprovalResponseDto
            {
                ApprovalId = approval.ApprovalId,
                ExpenseId = expense.ExpenseId,
                Status = approval.Status.ToString(),
                Comments = approval.Comments,
                Level = approval.Level,
                ApprovedAt = approval.ApprovedAt,
                ApproverName = financeUser?.UserName ?? ""
            };
        }

        // ======================================================
        // 3️⃣ ADMIN VIEW ALL APPROVALS
        // ======================================================
        public async Task<PagedResponse<CreateApprovalResponseDto>> GetAllApprovals(PaginationParams paginationParams)
        {
            // Join Approvals with Users for ApproverName
            var query = _context.Approvals
                .Join(
                    _context.Users,
                    approval => approval.ManagerId, // or FinanceId depending on your logic
                    user => user.UserId,
                    (approval, user) => new { approval, ApproverName = user.UserName }
                )
                .AsQueryable();

            // Total records for pagination
            var totalRecords = await query.CountAsync();

            // Apply pagination
            var pagedApprovals = await query
                .OrderBy(x => x.approval.ApprovalId) // default sort, can be customized
                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize)
                .Select(x => new CreateApprovalResponseDto
                {
                    ApprovalId = x.approval.ApprovalId,
                    ExpenseId = x.approval.ExpenseId,
                    Status = x.approval.Status.ToString(),
                    Comments = x.approval.Comments,
                    Level = x.approval.Level,
                    ApprovedAt = x.approval.ApprovedAt,
                    ApproverName = x.ApproverName
                })
                .ToListAsync();

            // Wrap in PagedResponse
            return new PagedResponse<CreateApprovalResponseDto>(
                pagedApprovals,
                totalRecords,
                paginationParams.PageNumber,
                paginationParams.PageSize
            );
        }
      
    }
}