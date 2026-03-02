//////using Microsoft.AspNetCore.Mvc.Filters;
//////using ReimbursementTrackerApp.Interfaces;
//////using ReimbursementTrackerApp.Models.DTOs;
//////using System.Security.Claims;

//////public class AuditLogActionFilter : IAsyncActionFilter
//////{
//////    private readonly IAuditLogService _auditLogService;

//////    public AuditLogActionFilter(IAuditLogService auditLogService)
//////    {
//////        _auditLogService = auditLogService;
//////    }

//////    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
//////    {
//////        // Execute the action first
//////        var executedContext = await next();

//////        // Skip if user not authenticated
//////        if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
//////            return;

//////        // Get UserId from token (ClaimTypes.NameIdentifier)
//////        var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";

//////        // Build action description: Controller + Action + optional route data
//////        var controllerName = context.ActionDescriptor.RouteValues["controller"];
//////        var actionName = context.ActionDescriptor.RouteValues["action"];
//////        var actionDescription = $"Executed {controllerName}.{actionName}";

//////        // Optional: include route parameters
//////        if (context.ActionArguments.Count > 0)
//////        {
//////            var args = string.Join(", ", context.ActionArguments.Select(a => $"{a.Key}={a.Value}"));
//////            actionDescription += $" with args: {args}";
//////        }

//////        // Create audit log
//////        var auditLogDto = new CreateAuditLogsRequestDto
//////        {
//////            UserId = userId,
//////            Action = actionDescription
//////        };

//////        await _auditLogService.CreateLog(auditLogDto);
//////    }
//////}
////using Microsoft.AspNetCore.Mvc.Filters;
////using Microsoft.AspNetCore.Mvc;
////using ReimbursementTrackerApp.Interfaces;
////using ReimbursementTrackerApp.Models.DTOs;
////using System.Security.Claims;

////public class AuditLogActionFilter : IAsyncActionFilter
////{
////    private readonly IAuditLogService _auditLogService;

////    public AuditLogActionFilter(IAuditLogService auditLogService)
////    {
////        _auditLogService = auditLogService;
////    }

////    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
////    {
////        // Execute the action first
////        var executedContext = await next();

////        try
////        {
////            var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
////            var role = context.HttpContext.User.FindFirstValue(ClaimTypes.Role) ?? "Unknown";
////            var actionName = context.ActionDescriptor.DisplayName ?? "UnknownAction";

////            var logRequest = new CreateAuditLogsRequestDto
////            {
////                UserId = userId,
////                Action = actionName,
////                Date = DateTime.Now
////            };

////            // Call service to save log
////            await _auditLogService.CreateLog(logRequest);

////        }
////        catch
////        {
////            // Don't break the main action if logging fails
////        }
////    }
////}
//using Microsoft.AspNetCore.Mvc.Filters;
//using System.Security.Claims;
//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models.DTOs;

//public class AuditLogActionFilter : IAsyncActionFilter
//{
//    private readonly IAuditLogService _auditLogService;

//    public AuditLogActionFilter(IAuditLogService auditLogService)
//    {
//        _auditLogService = auditLogService;
//    }

//    public async Task OnActionExecutionAsync(
//    ActionExecutingContext context,
//    ActionExecutionDelegate next)
//    {
//        var resultContext = await next();

//        var user = context.HttpContext.User;

//        // 🚨 Skip if user is not authenticated
//        if (user?.Identity == null || !user.Identity.IsAuthenticated)
//            return;

//        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
//        var role = user.FindFirstValue(ClaimTypes.Role);
//        var actionName = context.ActionDescriptor.DisplayName ?? "Unknown Action";

//        if (string.IsNullOrEmpty(userId))
//            return;

//        var logRequest = new CreateAuditLogsRequestDto
//        {
//            UserId = userId,
//            Action = actionName,
//            Date = DateTime.Now
//        };

//        await _auditLogService.CreateLog(logRequest, role ?? "");
//    }
//}
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

public class AuditLogActionFilter : IAsyncActionFilter
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogActionFilter(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }


    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        // Execute the action first
        var resultContext = await next();

        var user = context.HttpContext.User;

        // ✅ Skip if not authenticated
        if (user?.Identity == null || !user.Identity.IsAuthenticated)
            return;

        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var userName = user.FindFirstValue(ClaimTypes.Name);
        var roleClaim = user.FindFirstValue(ClaimTypes.Role);

        if (string.IsNullOrEmpty(userId))
            return;

        // ✅ Parse Role safely
        UserRole parsedRole = UserRole.Employee; // default

        if (!string.IsNullOrEmpty(roleClaim))
        {
            Enum.TryParse(roleClaim, true, out parsedRole);
        }

        var logRequest = new CreateAuditLogsRequestDto
        {
            UserId = userId,
            UserName = userName ?? "",
            Role = parsedRole,
            //CategoryName = null, // nullable now
            Action = context.ActionDescriptor.DisplayName ?? "Unknown Action",
            Date = DateTime.UtcNow
        };

        await _auditLogService.CreateLog(logRequest);
    }
}