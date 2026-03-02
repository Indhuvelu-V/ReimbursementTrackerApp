using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ReimbursementContext _context;
        private readonly INotificationService _notificationService;

        public PaymentService(ReimbursementContext context, INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        // =====================================================
        // 🔹 Complete Payment (Finance Only)
        // =====================================================
        public async Task<CreatePaymentResponseDto?> CompletePayment(
            string expenseId,
            string referenceNo,
            string paymentMode,
            string financeUserId)
        {
            try
            {
                var expense = await _context.Expenses
                    .Include(e => e.User)
                    .Include(e => e.Approvals)
                    .FirstOrDefaultAsync(e => e.ExpenseId == expenseId);

                if (expense == null)
                    throw new Exception("Expense not found.");

                var managerApproval = expense.Approvals?.FirstOrDefault(a => a.Status == ApprovalStatus.Approved);
                if (managerApproval == null)
                    throw new InvalidOperationException("Expense is not approved by manager.");

                var payment = await _context.Payments.FirstOrDefaultAsync(p => p.ExpenseId == expenseId);
                if (payment == null)
                {
                    payment = new Payment
                    {
                        PaymentId = Guid.NewGuid().ToString(),
                        ExpenseId = expenseId,
                        UserId = expense.UserId,
                        AmountPaid = expense.Amount,
                        PaymentStatus = PaymentStatusEnum.Pending
                    };
                    _context.Payments.Add(payment);
                }

                payment.PaymentStatus = PaymentStatusEnum.Paid;
                payment.PaymentDate = DateTime.Now;
                payment.ReferenceNo = referenceNo;
                payment.PaymentMode = paymentMode;

                expense.Status = ExpenseStatus.Paid;

                await _context.SaveChangesAsync();

                // 🔔 Notify Employee
                await _notificationService.CreateNotification(new CreateNotificationRequestDto
                {
                    UserId = expense.UserId,
                    Message = $"Your expense '{expense.ExpenseId}' has been paid successfully by Finance."
                });

                return MapToDto(payment, expense.User?.UserName ?? "");
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception("Database error while processing payment.", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while completing payment.", ex);
            }
        }

        // =====================================================
        // 🔹 Get All Payments
        // =====================================================
       
        public async Task<PagedResponse<CreatePaymentResponseDto>> GetAllPayments(PaginationParams paginationParams)
        {
            try
            {
                // Base query with User included
                var query = _context.Payments
                    .Include(p => p.User)
                    .AsQueryable();

                // Total records before pagination
                var totalRecords = await query.CountAsync();

                // Apply pagination
                var payments = await query
                    .OrderByDescending(p => p.PaymentDate) // newest payments first
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize)
                    .ToListAsync();

                // Map to DTO
                var paymentDtos = payments
                    .Select(p => MapToDto(p, p.User?.UserName ?? ""))
                    .ToList();

                // Wrap in PagedResponse
                return new PagedResponse<CreatePaymentResponseDto>(
                    paymentDtos,
                    totalRecords,
                    paginationParams.PageNumber,
                    paginationParams.PageSize
                );
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching all payments.", ex);
            }
        }

        // =====================================================
        // 🔹 Get Payment By ExpenseId (Role-based)
        // =====================================================
        public async Task<CreatePaymentResponseDto?> GetPaymentByExpenseId(string expenseId, string userId, string role)
        {
            try
            {
                var payment = await _context.Payments
                    .Include(p => p.User)
                    .FirstOrDefaultAsync(p => p.ExpenseId == expenseId);

                if (payment == null)
                    return null;

                if (role == "Employee" && payment.UserId != userId)
                    return null;

                return MapToDto(payment, payment.User?.UserName ?? "");
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching payment.", ex);
            }
        }

        // =====================================================
        // 🔹 Helper Mapping
        // =====================================================
        private CreatePaymentResponseDto MapToDto(Payment payment, string userName)
        {
            return new CreatePaymentResponseDto
            {
                PaymentId = payment.PaymentId,
                UserId = payment.UserId ?? "",
                UserName = userName,
                AmountPaid = payment.AmountPaid,
                PaymentStatus = payment.PaymentStatus.ToString(),
                PaymentMode = payment.PaymentMode ?? "",
                ReferenceNo = payment.ReferenceNo ?? "",
                PaymentDate = payment.PaymentDate ?? DateTime.Now
            };
        }
    }
}