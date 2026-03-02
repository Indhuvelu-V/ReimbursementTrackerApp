using Azure.Core;
using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.DTOs;

public class NotificationService : INotificationService
{
    private readonly ReimbursementContext _context;

    public NotificationService(ReimbursementContext context)
    {
        _context = context;
    }

    // =====================================================
    // 🔹 CREATE NOTIFICATION (Manager creates notification)
    // =====================================================
    public async Task<CreateNotificationResponseDto> CreateNotification(CreateNotificationRequestDto request)
    {
        try
        {
            var notification = new Notification
            {
                NotificationId = Guid.NewGuid().ToString(),
                UserId = request.UserId,
                Message = request.Message,
                Description = request.Description,
                ReadStatus = "Unread",
                SenderRole = "Manager",
                CreatedAt = DateTime.Now
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return new CreateNotificationResponseDto
            {
                NotificationId = notification.NotificationId,
                UserId = notification.UserId,
                Message = notification.Message,
                Description = notification.Description,
                ReadStatus = notification.ReadStatus,
                SenderRole = notification.SenderRole,
                CreatedAt = notification.CreatedAt
            };
        }
        catch (DbUpdateException dbEx)
        {
            throw new Exception("Database error while creating notification.", dbEx);
        }
        catch (Exception ex)
        {
            throw new Exception("Unexpected error while creating notification.", ex);
        }
    }

    // =====================================================
    // 🔹 GET NOTIFICATIONS BY USER
    // =====================================================
    public async Task<IEnumerable<CreateNotificationResponseDto>> GetNotificationsByUser(string userId)
    {
        try
        {
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return notifications.Select(n => new CreateNotificationResponseDto
            {
                NotificationId = n.NotificationId,
                UserId = n.UserId,
                Message = n.Message,
                Reply = n.Reply,
                Description = n.Description,
                ReadStatus = n.ReadStatus,
                SenderRole = n.SenderRole,
                CreatedAt = n.CreatedAt
            });
        }
        catch (DbUpdateException dbEx)
        {
            throw new Exception("Database error while fetching notifications.", dbEx);
        }
        catch (Exception ex)
        {
            throw new Exception("Unexpected error while fetching notifications.", ex);
        }
    }

   

    // =====================================================
    // 🔹 REPLY TO NOTIFICATION (Employee replies to Manager)
    // =====================================================
    public async Task<CreateNotificationResponseDto?> ReplyNotification(ReplyNotificationRequestDto request, string employeeId)
    {
        try
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.NotificationId == request.NotificationId && n.UserId == employeeId);

            if (notification == null || notification.SenderRole != "Manager")
                return null;

            notification.Reply = request.Reply;
            await _context.SaveChangesAsync();

            return new CreateNotificationResponseDto
            {
                NotificationId = notification.NotificationId,
                UserId = notification.UserId,
                Message = notification.Message,
                Reply = notification.Reply,
                Description = notification.Description,
                ReadStatus = notification.ReadStatus,
                SenderRole = notification.SenderRole,
                CreatedAt = notification.CreatedAt
            };
        }
        catch (DbUpdateException dbEx)
        {
            throw new Exception("Database error while replying to notification.", dbEx);
        }
        catch (Exception ex)
        {
            throw new Exception("Unexpected error while replying to notification.", ex);
        }
    }
}