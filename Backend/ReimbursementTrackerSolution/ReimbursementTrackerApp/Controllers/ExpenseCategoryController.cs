
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models.DTOs;
//using ReimbursementTrackerApp.Models.Enums;

//namespace ReimbursementTrackerApp.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class ExpenseCategoryController : ControllerBase
//    {
//        private readonly IExpenseCategoryService _categoryService;

//        public ExpenseCategoryController(IExpenseCategoryService categoryService)
//        {
//            _categoryService = categoryService;
//        }

//        // =====================================================
//        // 🔹 CREATE CATEGORY (Enum Based)
//        // Example: POST api/ExpenseCategory/Travel
//        // =====================================================
//        //[HttpPost("{categoryType}")]
//        //[Authorize(Roles = "Admin,Manager,Employee,Finance")]
//        //public async Task<IActionResult> CreateCategory(ExpenseCategoryType categoryType)
//        //{
//        //    try
//        //    {
//        //        var result = await _categoryService.CreateCategory(categoryType);
//        //        return Ok(result);
//        //    }
//        //    catch (ArgumentException ex)
//        //    {
//        //        return BadRequest(new { message = ex.Message });
//        //    }
//        //    catch (InvalidOperationException ex)
//        //    {
//        //        return Conflict(new { message = ex.Message });
//        //    }
//        //    catch (KeyNotFoundException ex)
//        //    {
//        //        return NotFound(new { message = ex.Message });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        return StatusCode(500, new { message = ex.Message });
//        //    }
//        //}
//        // =====================================================
//        // 🔹 Update Category Limit (Admin only)
//        // =====================================================
//        [HttpPut]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> UpdateCategoryLimit([FromBody] CreateExpenseCategoryRequestDto request)
//        {
//            try
//            {
//                var result = await _categoryService.CreateCategory(request);
//                return Ok(result);
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { message = ex.Message });
//            }
//            catch (ArgumentException ex)
//            {
//                return BadRequest(new { message = ex.Message });
//            }
//            catch (InvalidOperationException ex)
//            {
//                return Conflict(new { message = ex.Message });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = ex.Message });
//            }
//        }


//        // =====================================================
//        // 🔹 GET ALL CATEGORIES
//        // Example: GET api/ExpenseCategory
//        // =====================================================
//        [HttpGet("All")]
//        [Authorize(Roles = "Admin,Manager,Employee,Finance")]
//        public async Task<IActionResult> GetAllCategories()
//        {
//            try
//            {
//                var categories = await _categoryService.GetAllCategories();
//                return Ok(categories);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = ex.Message });
//            }
//        }
//    }
//}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;
using ReimbursementTrackerApp.Services;

namespace ReimbursementTrackerApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpenseCategoryController : ControllerBase
    {
        private readonly IExpenseCategoryService _categoryService;

        public ExpenseCategoryController(IExpenseCategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // 🔹 Update category limit (Admin only)
        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCategoryLimit([FromBody] CreateExpenseCategoryRequestDto request)
        {
            try
            {
                var result = await _categoryService.UpdateCategoryLimit(request);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // 🔹 Get all categories
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Employee,Finance")]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategories();
            return Ok(categories);
        }

        // 🔹 Get category by type
        [HttpGet("{categoryType}")]
        [Authorize(Roles = "Admin,Manager,Employee,Finance")]
        public async Task<IActionResult> GetCategoryByType(ExpenseCategoryType categoryType)
        {
            try
            {
                var category = await _categoryService.GetCategoryByType(categoryType);
                return Ok(category);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}