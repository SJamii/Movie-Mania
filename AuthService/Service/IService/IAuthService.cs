using AuthService.Dto;

namespace AuthService.Service.IService
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task<RegisterResponse?> RegisterAsync(RegisterRequest request);
        string GenerateJwtToken(string userName);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}
