//namespace ReimbursementTrackerApp.Models.DTOs
//{
//    public class CheckUserResponseDto
//    {
//        public string Username { get; set; } = string.Empty;
//        public string Token { get; set; } = string.Empty;
//        public string Role { get; set; } = string.Empty;
//    }
//}
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Models.DTOs
{
    public class CheckUserResponseDto
    {
        public string UserId { get; set; } = string.Empty;

        // Changed from Username to UserId
        public string UserName { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public UserRole Role { get; set; } 
    }
}