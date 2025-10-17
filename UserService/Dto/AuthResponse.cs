using UserService.Model;

namespace UserService.Dto
{
    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public User User { get; set; } = null!;
    }
}
