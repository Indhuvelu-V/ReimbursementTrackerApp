//using Microsoft.AspNetCore.Mvc;
//using ReimbursementTrackerApp.Exceptions;
//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models.DTOs;

//namespace ReimbursementTrackerApp.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class AuthController : ControllerBase
//    {
//        private readonly IAuthService _authService;

//        public AuthController(IAuthService authService)
//        {
//            _authService = authService;
//        }

//        [HttpPost("login")]
//        public async Task<IActionResult> Login([FromBody] CheckUserRequestDto request)
//        {
//            try
//            {
//                var result = await _authService.CheckUser(request);
//                return Ok(result);
//            }
//            catch (UnAuthorizedException ex)
//            {
//                return Unauthorized(new { message = ex.Message });
//            }
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp.Exceptions;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Services;

namespace ReimbursementTrackerApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        //private readonly object _tokenService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] CheckUserRequestDto request)
        {
            try
            {
                var result = await _authService.CheckUser(request);
                return Ok(result);
            }
            catch (UnAuthorizedException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

    }
}