using LoanManagement.Models;
using LoanManagement.Models.DTOs;

namespace LoanManagement.Service
{
    public interface ILoginService
    {
        Task<LoginResponseDTO?> Login(LoginRequestDTO loginRequest);
        Task<bool> Register(RegisterDTO registerDTO);
        Task<UserProfileDTO?> GetProfile(int userId);
        Task<bool> ChangePassword(int userId, ChangePasswordDTO changePasswordDTO);
    }
}
