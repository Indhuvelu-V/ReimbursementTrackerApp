

using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly ReimbursementContext _context;

        public AuditLogService(ReimbursementContext context)
        {
            _context = context;
        }

        // =====================================================
        // 🔹 CREATE LOG (Any role, optional)
        // =====================================================
      
        public async Task<CreateAuditLogsResponseDto> CreateLog(CreateAuditLogsRequestDto request)
        {
            try
            {
                var log = new AuditLog
                {
                    LogId = Guid.NewGuid().ToString(),
                    UserId = request.UserId,
                    UserName = request.UserName,
                    Role = request.Role,
                    //CategoryName = request.CategoryName,
                    Action = request.Action,
                    Date = request.Date
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();

                return new CreateAuditLogsResponseDto
                {
                    LogId = log.LogId,
                    UserId = log.UserId,
                    UserName = log.UserName,
                    Role = log.Role,
                    //CategoryName = log.CategoryName,
                    Action = log.Action,
                    Date = log.Date
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error while creating audit log", ex);
            }
        }

        // =====================================================
        // 🔹 GET ALL LOGS (Admin only)
        // =====================================================
       
        public async Task<PagedResponse<CreateAuditLogsResponseDto>> GetAllLogs(PaginationParams paginationParams)
        {
            try
            {
                // Base query with Include for User
                var query = _context.AuditLogs
                    .Include(a => a.User)
                    .AsQueryable();

                // Total count before pagination
                var totalRecords = await query.CountAsync();

                // Apply pagination
                var logs = await query
                    .OrderByDescending(l => l.Date) // newest first
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize)
                    .Select(log => new CreateAuditLogsResponseDto
                    {
                        LogId = log.LogId,
                        UserId = log.UserId,
                        UserName = log.User != null ? log.User.UserName : "",
                        Role = log.Role,
                        Action = log.Action,
                        Date = log.Date
                    })
                    .ToListAsync();

                // Wrap in PagedResponse
                return new PagedResponse<CreateAuditLogsResponseDto>(
                    logs,
                    totalRecords,
                    paginationParams.PageNumber,
                    paginationParams.PageSize
                );
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception("Database error while fetching audit logs.", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while fetching audit logs.", ex);
            }
        }



    }
}
