
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReimbursementTrackerApp.Interfaces
{
    public interface IPaymentService
    {
        // Finance completes a payment
        Task<CreatePaymentResponseDto?> CompletePayment(
            string expenseId,
            string referenceNo,
            string paymentMode,
            string financeUserId);

        // Admin views all payments
        //Task<IEnumerable<CreatePaymentResponseDto>> GetAllPayments();
        Task<PagedResponse<CreatePaymentResponseDto>> GetAllPayments(PaginationParams paginationParams);


        // Get payment by expense, role-based access
        Task<CreatePaymentResponseDto?> GetPaymentByExpenseId(
            string expenseId,
            string userId,
            string role);
    }
}