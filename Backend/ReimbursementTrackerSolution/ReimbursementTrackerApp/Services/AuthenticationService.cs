using ReimbursementTrackerApp.Exceptions;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.DTOs;
using System.Security.Claims;

namespace ReimbursementTrackerApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<string, User> _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IPasswordService _passwordService;

        public AuthService(
            IRepository<string, User> userRepository,
            IPasswordService passwordService,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _tokenService = tokenService;
        }

        public async Task<CheckUserResponseDto> CheckUser(CheckUserRequestDto request)
        {
            // 🔹 1️⃣ Get user by UserId
            var user = await _userRepository.GetByIdAsync(request.UserId);

            if (user == null)
                throw new UnAuthorizedException("Invalid UserId");

            // 🔹 2️⃣ Validate password properly
            var hashedInputPassword = _passwordService.HashPassword(
                request.Password,
                user.PasswordHash,
                out byte[] newHash);

            for (int i = 0; i < hashedInputPassword.Length; i++)
            {
                if (hashedInputPassword[i] != user.Password[i])
                    throw new UnAuthorizedException("Invalid Password");
            }

            // 🔹 3️⃣ Create Token Payload (ADD USERNAME HERE)
            var tokenPayload = new TokenPayloadDto
            {
                UserId = user.UserId,
                UserName = user.UserName,   // ✅ ADD THIS
                Role = user.Role
            };

            var token = _tokenService.CreateToken(tokenPayload);

            // 🔹 4️⃣ Return Response (ADD USERNAME HERE)
            //return new CheckUserResponseDto
            //{
            //    UserId = user.UserId,
            //    UserName = user.UserName,   // ✅ ADD THIS
            //    Role = user.Role,
            //    Token = token
            //};
            return new CheckUserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Role = user.Role,   // Convert enum to string
                                               //Department = user.Department.ToString(), // Uncomment if you want department
                Token = token
            };
        }
    }
}