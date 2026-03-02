//using ReimbursementTrackerApp.Models.DTOs;
//using ReimbursementTrackerApp.Models.Enums;

//namespace ReimbursementTrackerApp.Interfaces
//{
//    public interface IExpenseCategoryService
//    {
//        Task<CreateExpenseCategoryResponseDto> CreateCategory(ExpenseCategoryType categoryType);

//        Task<IEnumerable<CreateExpenseCategoryResponseDto>> GetAllCategories();
//    }
//}

using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Services
{
    public interface IExpenseCategoryService
    {
        // Update the max limit of an existing category
        Task<CreateExpenseCategoryResponseDto> UpdateCategoryLimit(CreateExpenseCategoryRequestDto request);

        // Get all categories
        Task<List<CreateExpenseCategoryResponseDto>> GetAllCategories();

        // Get single category by type
        Task<CreateExpenseCategoryResponseDto> GetCategoryByType(ExpenseCategoryType categoryType);
    }
}