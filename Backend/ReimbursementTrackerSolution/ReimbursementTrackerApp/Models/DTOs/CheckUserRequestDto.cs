//using System.ComponentModel.DataAnnotations;

//namespace ReimbursementTrackerApp.Models.DTOs
//{
//    public class CheckUserRequestDto
//    {
//        [Required(ErrorMessage = "Username is required.")]
//        //public string Username { get; set; } = string.Empty;
//        public string Username { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Password is required.")]
//        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
//        public string Password { get; set; } = string.Empty;
//        //public string Role { get; set; } = string.Empty;

//    }
//}
using System.ComponentModel.DataAnnotations;

namespace ReimbursementTrackerApp.Models.DTOs
{
    public class CheckUserRequestDto
    {
        [Required(ErrorMessage = "UserId is required.")]
        public string UserId { get; set; } = string.Empty;// Changed from Username to UserId
        [Required(ErrorMessage = "Username is required.")]
        public string UserName { get; set; } = string.Empty;


        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; } = string.Empty;
    }
}