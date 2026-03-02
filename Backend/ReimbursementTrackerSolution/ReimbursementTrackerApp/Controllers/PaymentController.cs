
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using System.Security.Claims;

namespace ReimbursementTrackerApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentController(IPaymentService service)
        {
            _service = service;
        }

        // =====================================================
        // 🔹 Complete Payment (Finance Only)
        // =====================================================
        [HttpPost("complete")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> CompletePayment([FromBody] CreatePaymentRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var financeUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var payment = await _service.CompletePayment(
                    request.ExpenseId,
                    request.ReferenceNo,
                    request.PaymentMode,
                    financeUserId
                );

                return Ok(payment);
            }
            catch (InvalidOperationException ioEx)
            {
                return BadRequest(new { message = ioEx.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to process payment.", details = ex.Message });
            }
        }

        // =====================================================
        // 🔹 Get Payment by ExpenseId
        // =====================================================
        [HttpGet("{expenseId}")]
        [Authorize(Roles = "Employee,Finance,Admin,Manager")]
        public async Task<IActionResult> GetPaymentByExpenseId(string expenseId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var role = User.FindFirstValue(ClaimTypes.Role);

                var payment = await _service.GetPaymentByExpenseId(expenseId, userId, role);

                if (payment == null)
                    return NotFound(new { message = "Payment not found or access denied." });

                return Ok(payment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch payment.", details = ex.Message });
            }
        }

        // =====================================================
        // 🔹 Get All Payments (Admin/Finance)
        // =====================================================
        [HttpGet]
        [Authorize(Roles = "Finance,Admin")]
        //public async Task<IActionResult> GetAllPayments()
        public async Task<IActionResult> GetAllPayments([FromQuery] PaginationParams paginationParams)
        {
            try
            {
                var payments = await _service.GetAllPayments(paginationParams);
                return Ok(payments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch payments.", details = ex.Message });
            }
        }
    }
}