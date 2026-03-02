//namespace ReimbursementTrackerApp.Models.DTOs
//{
//    public class TokenPayloadDto
//    {
//        public string Username { get; set; } = string.Empty;
//        public string Role { get; set; } = string.Empty;
//    }
//}
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Models.DTOs
{
    public class TokenPayloadDto
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;// Changed from Username to UserId
        //public string Role { get; set; } = string.Empty;

        public UserRole Role { get; set; }    // Enum
            //public DepartmentType Department { get; set; } // Optional if you want in token
        
    }
}