//using ReimbursementTrackerApp.Models.DTOs;

//namespace ReimbursementTrackerApp.Interfaces
//{
//    public interface IAuditLogService
//    {
//        Task<CreateAuditLogsResponseDto?> CreateLog(CreateAuditLogsRequestDto request);
//        Task<IEnumerable<CreateAuditLogsResponseDto>> GetAllLogs();
//        Task<IEnumerable<CreateAuditLogsResponseDto>> GetLogsByUserId(string userId);
//    }
//}
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;

namespace ReimbursementTrackerApp.Interfaces
{
    public interface IAuditLogService
    {
        //Task<CreateAuditLogsResponseDto> CreateLog(CreateAuditLogsRequestDto request, string role = "");
        Task<CreateAuditLogsResponseDto> CreateLog(CreateAuditLogsRequestDto request);
        //Task<IEnumerable<CreateAuditLogsResponseDto>> GetAllLogs(); // Admin only
        Task<PagedResponse<CreateAuditLogsResponseDto>> GetAllLogs(PaginationParams paginationParams);
    }
}