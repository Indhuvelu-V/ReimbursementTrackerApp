//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using ReimbursementTrackerApp.Exceptions;
//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models.DTOs;
//using ReimbursementTrackerApp.Models.Enums;
//using ReimbursementTrackerApp.Services;
//using System.Security.Claims;

//namespace ReimbursementTrackerApp.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class ExpenseController : ControllerBase
//    {
//        private readonly IExpenseService _service;

//        public ExpenseController(IExpenseService service)
//        {
//            _service = service;
//        }

//        // =====================================================
//        // 🔹 CREATE EXPENSE (Employee only)
//        // =====================================================

//        //[HttpPost("create")]
//        //[Authorize(Roles = "Employee,Manager,Finance,Admin")]
//        //public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseRequestDto request)
//        //{
//        //    if (!ModelState.IsValid)
//        //        return BadRequest(ModelState);

//        //    try
//        //    {
//        //        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//        //        var expense = await _service.CreateExpense(request, userId);

//        //        if (expense == null)
//        //            return NotFound(new { message = "Category not found or could not create expense." });

//        //        return Ok(expense);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        return StatusCode(500, new { message = "Failed to create expense.", details = ex.Message });
//        //    }
//        //}

//        [HttpPost("Create")]
//        [Authorize(Roles = "Employee,Manager,Finance,Admin")]
//        public async Task<IActionResult> CreateExpense(CreateExpenseRequestDto request)
//        {
//            try
//            {
//                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

//                if (string.IsNullOrEmpty(userId))
//                    return Unauthorized();

//                var result = await _service.CreateExpense(request, userId);

//                return Ok(result);
//            }
//            catch (BadRequestException ex)
//            {
//                return BadRequest(new
//                {
//                    message = ex.Message
//                });
//            }
//            catch (Exception)
//            {
//                return StatusCode(500, new
//                {
//                    message = "An unexpected error occurred."
//                });
//            }
//        }
//        //=================================
//        // submit expense
//        //================================
//        //[HttpPost("submit/{id}")]
//        //[Authorize(Roles = "Employee,Manager,Finance,Admin")]
//        //public async Task<IActionResult> SubmitExpense(Guid id)
//        //{
//        //    try
//        //    {
//        //        var result = await _service.SubmitExpense(id);
//        //        return Ok(new { message = result });
//        //    }
//        //    catch (KeyNotFoundException ex)
//        //    {
//        //        return NotFound(new { message = ex.Message });
//        //    }
//        //    catch (InvalidOperationException ex)
//        //    {
//        //        return BadRequest(new { message = ex.Message });
//        //    }
//        //    catch (Exception)
//        //    {
//        //        return StatusCode(500, new { message = "An unexpected error occurred." });
//        //    }
//        //}
//        [HttpPost("submit/{expenseid}")]
//        [Authorize(Roles = "Employee,Manager,Finance,Admin")]
//        public async Task<IActionResult> SubmitExpense(string id)
//        {
//            try
//            {
//                var result = await _service.SubmitExpense(id);
//                return Ok(new { message = result });
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { message = ex.Message });
//            }
//            catch (InvalidOperationException ex)
//            {
//                return BadRequest(new { message = ex.Message });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = ex.Message, stackTrace = ex.StackTrace });
//            }
//        }
//        // =====================================================
//        // 🔹 GET EXPENSE BY ID
//        // =====================================================
//        [HttpGet("{expenseId}")]
//        //[HttpGet("{id}")]
//        [Authorize(Roles = "Manager,Finance,Admin")]
//        public async Task<IActionResult> GetExpenseById(string expenseId)
//        {
//            try
//            {
//                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//                var role = User.FindFirstValue(ClaimTypes.Role);

//                var expense = await _service.GetExpenseById(expenseId, userId, role);

//                if (expense == null)
//                    return NotFound(new { message = "Expense not found or access denied." });

//                return Ok(expense);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "Failed to fetch expense.", details = ex.Message });
//            }
//        }

//        // =====================================================
//        // 🔹 GET ALL EXPENSES
//        // =====================================================
//        [HttpGet("all")]
//        [Authorize(Roles = "Manager,Finance,Admin")]
//        public async Task<IActionResult> GetAllExpenses()
//        {
//            try
//            {
//                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//                var role = User.FindFirstValue(ClaimTypes.Role);

//                var expenses = await _service.GetAllExpenses(userId, role);
//                return Ok(expenses);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "Failed to fetch expenses.", details = ex.Message });
//            }
//        }
//    }
//}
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
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _service;

        public ExpenseController(IExpenseService service)
        {
            _service = service;
        }

        // =====================================================
        // 🔹 CREATE EXPENSE
        // =====================================================
        [HttpPost("Create")]
        [Authorize(Roles = "Employee,Manager,Finance,Admin")]
        public async Task<IActionResult> CreateExpense(CreateExpenseRequestDto request)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var result = await _service.CreateExpense(request, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
            }
        }

        // =====================================================
        // 🔹 SUBMIT EXPENSE
        // =====================================================
        [HttpPost("Submit/{expenseId}")]
        [Authorize(Roles = "Employee,Manager,Finance,Admin")]
        public async Task<IActionResult> SubmitExpense(string expenseId)
        {
            try
            {
                var result = await _service.SubmitExpense(expenseId);
                return Ok(result); // DTO already includes message & notification
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message, stackTrace = ex.StackTrace });
            }
        }

        // =====================================================
        // 🔹 GET EXPENSE BY ID
        // =====================================================
        [HttpGet("{expenseId}")]
        [Authorize(Roles = "Manager,Finance,Admin")]
        public async Task<IActionResult> GetExpenseById(string expenseId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var role = User.FindFirstValue(ClaimTypes.Role);

                var expense = await _service.GetExpenseById(expenseId, userId, role);
                if (expense == null)
                    return NotFound(new { message = "Expense not found or access denied." });

                return Ok(expense);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch expense.", details = ex.Message });
            }
        }

        // =====================================================
        // 🔹 GET ALL EXPENSES
        // =====================================================
        [HttpGet("all")]
        [Authorize(Roles = "Manager,Finance,Admin")]
        //public async Task<IActionResult> GetAllExpenses()
        public async Task<IActionResult> GetAllExpenses([FromQuery] PaginationParams paginationParams)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var role = User.FindFirstValue(ClaimTypes.Role);

                var expenses = await _service.GetAllExpenses(userId, role, paginationParams);
                return Ok(expenses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch expenses.", details = ex.Message });
            }
        }
    }
}