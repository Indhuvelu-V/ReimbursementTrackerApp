////using ReimbursementTrackerApp.Models.DTOs;

////namespace ReimbursementTrackerApp.Interfaces
////{
////    public interface IExpenseService
////    {
////        Task<CreateExpenseResponseDto> CreateExpense(CreateExpenseRequestDto request);
////        Task<IEnumerable<CreateExpenseResponseDto>> GetAllExpenses();
////        Task<CreateExpenseResponseDto?> GetExpenseById(string expenseId);
////        //Task<bool> DeleteExpense(string expenseId);
////        //Task<CreateExpenseResponseDto?> UpdateExpense(string expenseId, CreateExpenseRequestDto request);

////        //Task<CreateExpenseResponseDto> CreateExpense(CreateExpenseRequestDto request);

////    }
////}
//using ReimbursementTrackerApp.Models.DTOs;

//public interface IExpenseService
//{
//    Task<CreateExpenseResponseDto?> CreateExpense(
//        CreateExpenseRequestDto request,
//        string userId);

//    Task<CreateExpenseResponseDto?> GetExpenseById(
//        string expenseId,
//        string userId,
//        string role);

//    Task<IEnumerable<CreateExpenseResponseDto>> GetAllExpenses(
//        string userId,
//        string role);

//    Task<string> SubmitExpense(string id);

//}

using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReimbursementTrackerApp.Interfaces
{
    public interface IExpenseService
    {
        // 🔹 Create a new expense
        Task<CreateExpenseResponseDto?> CreateExpense(CreateExpenseRequestDto request, string userId);

        // 🔹 Submit an existing expense (only Draft can be submitted)
        Task<CreateExpenseResponseDto?> SubmitExpense(string expenseId);

        // 🔹 Get expense by ID (Employee/Manager/Admin)
        Task<CreateExpenseResponseDto?> GetExpenseById(string expenseId, string userId, string role);

        // 🔹 Get all expenses (filter by user/role)
        //Task<IEnumerable<CreateExpenseResponseDto>> GetAllExpenses(string userId, string role);
        Task<PagedResponse<CreateExpenseResponseDto>> GetAllExpenses(
           string userId,
           string role,
           PaginationParams paginationParams
       );
    }
}