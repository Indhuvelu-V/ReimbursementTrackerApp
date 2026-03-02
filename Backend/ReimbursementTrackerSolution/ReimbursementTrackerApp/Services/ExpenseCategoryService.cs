
using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Data;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Services
{
    public class ExpenseCategoryService : IExpenseCategoryService
    {
        private readonly ReimbursementContext _context;

        public ExpenseCategoryService(ReimbursementContext context)
        {
            _context = context;
        }

        // Update the MaxLimit of an existing category
        public async Task<CreateExpenseCategoryResponseDto> UpdateCategoryLimit(CreateExpenseCategoryRequestDto request)
        {
            var category = await _context.ExpenseCategories
                .FirstOrDefaultAsync(c => c.CategoryName == request.CategoryName);

            if (category == null)
                throw new KeyNotFoundException("Category not found.");

            if (request.MaxLimit <= 0)
                throw new ArgumentException("MaxLimit must be greater than zero.");

            category.MaxLimit = request.MaxLimit;

            await _context.SaveChangesAsync();

            return new CreateExpenseCategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName.ToString(),
                MaxLimit = category.MaxLimit
            };
        }

        // Get all categories
        public async Task<List<CreateExpenseCategoryResponseDto>> GetAllCategories()
        {
            return await _context.ExpenseCategories
                .Select(c => new CreateExpenseCategoryResponseDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName.ToString(),
                    MaxLimit = c.MaxLimit
                })
                .ToListAsync();
        }

        // Get single category by type
        public async Task<CreateExpenseCategoryResponseDto> GetCategoryByType(ExpenseCategoryType categoryType)
        {
            var category = await _context.ExpenseCategories
                .FirstOrDefaultAsync(c => c.CategoryName == categoryType);

            if (category == null)
                throw new KeyNotFoundException("Category not found.");

            return new CreateExpenseCategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName.ToString(),
                MaxLimit = category.MaxLimit
            };
        }
    }
}