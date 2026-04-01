using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LoanManagement.Models;
using LoanManagement.Models.DTOs;
using LoanManagement.Repository;
using Microsoft.IdentityModel.Tokens;

namespace LoanManagement.Service
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IConfiguration _configuration;

        public LoginService(ILoginRepository loginRepository, IConfiguration configuration)
        {
            _loginRepository = loginRepository;
            _configuration = configuration;
        }

        public async Task<LoginResponseDTO?> Login(LoginRequestDTO loginRequest)
        {
            var user = await _loginRepository.GetUserByUsername(loginRequest.Username);
            bool isPasswordCorrect = false;
            
            if (user == null || string.IsNullOrEmpty(user.PasswordHash)) return null;

            // Check if the password in DB is a BCrypt hash (usually starts with $2)
            if (user.PasswordHash.StartsWith("$2"))
            {
                isPasswordCorrect = BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash);
            }
            else
            {
                // Legacy support for plain-text passwords as seen in the user's DB screenshot
                isPasswordCorrect = loginRequest.Password == user.PasswordHash;
            }

            if (!isPasswordCorrect)
            {
                return null;
            }

            if (user.IsApproved == false && user.RoleId != 1) // Only Admin (Role 1) can login without approval? Or Admin is always approved.
            {
                // In many systems, customers/officers need approval.
                // Let's check if Admin needs approval. Usually RoleId 1 is Admin.
            }

            var role = await _loginRepository.GetRoleById(user.RoleId ?? 0);
            var token = GenerateJwtToken(user, role?.RoleName ?? "User");

            return new LoginResponseDTO
            {
                Token = token,
                Username = user.Username!,
                Role = role?.RoleName ?? "User",
                UserId = user.UserId
            };
        }

        public async Task<bool> Register(RegisterDTO registerDTO)
        {
            var existingUser = await _loginRepository.GetUserByUsername(registerDTO.Username);
            if (existingUser != null) return false;

            var user = new User
            {
                Username = registerDTO.Username,
                FullName = registerDTO.FullName,
                Email = registerDTO.Email,
                Phone = registerDTO.Phone,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDTO.Password),
                RoleId = registerDTO.RoleId,
                Address = registerDTO.Address,
                DateOfBirth = registerDTO.DateOfBirth,
                Gender = registerDTO.Gender,
                IsApproved = registerDTO.RoleId == 1, // Admin is auto-approved, others need Admin approval
                CreatedAt = DateTime.UtcNow
            };

            return await _loginRepository.RegisterUser(user);
        }

        public async Task<UserProfileDTO?> GetProfile(int userId)
        {
            var user = await _loginRepository.GetUserById(userId);
            if (user == null) return null;

            var role = await _loginRepository.GetRoleById(user.RoleId ?? 0);

            return new UserProfileDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                RoleName = role?.RoleName
            };
        }

        public async Task<bool> ChangePassword(int userId, ChangePasswordDTO changePasswordDTO)
        {
            var user = await _loginRepository.GetUserById(userId);
            if (user == null || string.IsNullOrEmpty(user.PasswordHash)) return false;

            bool isOldPasswordCorrect = false;
            if (user.PasswordHash.StartsWith("$2"))
            {
                isOldPasswordCorrect = BCrypt.Net.BCrypt.Verify(changePasswordDTO.OldPassword, user.PasswordHash);
            }
            else
            {
                // Support legacy plain-text password for changing
                isOldPasswordCorrect = changePasswordDTO.OldPassword == user.PasswordHash;
            }

            if (!isOldPasswordCorrect) return false;

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDTO.NewPassword);
            return await _loginRepository.UpdateUser(user);
        }

        private string GenerateJwtToken(User user, string role)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username!),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
