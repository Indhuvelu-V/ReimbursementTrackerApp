

//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using ReimbursementTrackerApp.Interfaces;

//[ApiController]
//[Route("api/[controller]")]
//[Authorize(Roles = "Admin")] // ✅ Only admins can view logs
//public class AuditLogController : ControllerBase
//{
//    private readonly IAuditLogService _auditLogService;

//    public AuditLogController(IAuditLogService auditLogService)
//    {
//        _auditLogService = auditLogService;
//    }

//    [HttpGet("all")]
//    public async Task<IActionResult> GetAllLogs()
//    {
//        var logs = await _auditLogService.GetAllLogs();
//        return Ok(logs);
//    }
//}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;

namespace ReimbursementTrackerApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogsController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        // =====================================================
        // 🔹 CREATE AUDIT LOG (any authenticated user)
        // =====================================================
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateLog(CreateAuditLogsRequestDto request)
        {
            try
            {
                // Optionally, pass role from token
                var role = User.FindFirst("role")?.Value ?? "";
                var result = await _auditLogService.CreateLog(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // =====================================================
        // 🔹 GET ALL AUDIT LOGS (Admin only)
        // =====================================================
        [HttpGet("auditlogs")]
        [Authorize(Roles = "Admin")]
        //public async Task<IActionResult> GetAllLogs()
        public async Task<IActionResult> GetAllLogs([FromQuery] PaginationParams paginationParams)
        {
            try
            {
                var logs = await _auditLogService.GetAllLogs(paginationParams);
                return Ok(logs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}