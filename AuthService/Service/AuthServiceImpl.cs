using AuthService.Dto;
using AuthService.Service.IService;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace UserService.Service
{
    public class AuthServiceImpl : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly IBaseService _baseService;

        public AuthServiceImpl(IConfiguration configuration, IBaseService baseService)
        {
            _configuration = configuration;
            _baseService = baseService;
        }

        //public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        //{
        //    var user = await _userService.GetUserByUsernameAsync(request.Username);
        //    if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
        //        return null;

        //    user.LastLoginAt = DateTime.UtcNow;
        //    await _userService.UpdateUserAsync(user.Id, user);

        //    var token = GenerateJwtToken(user);
        //    return new AuthResponse { Token = token, User = user };
        //}

        //public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        //{
        //    // Check if user already exists
        //    var existingUser = await _userService.GetUserByUsernameAsync(request.Username);
        //    if (existingUser != null) return null;

        //    existingUser = await _userService.GetUserByEmailAsync(request.Email);
        //    if (existingUser != null) return null;

        //    // Create new user
        //    var user = new User
        //    {
        //        Username = request.Username,
        //        Email = request.Email,
        //        PasswordHash = HashPassword(request.Password),
        //        FirstName = request.FirstName,
        //        LastName = request.LastName
        //    };

        //    var createdUser = await _userService.CreateUserAsync(user);
        //    var token = GenerateJwtToken(createdUser);

        //    return new AuthResponse { Token = token, User = createdUser };
        //}

        //public string GenerateJwtToken(string user)
        //{
        //    var key = _configuration["Jwt:Key"] ?? "SuperSecretKeyForJWTTokenGeneration12345";
        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var keyBytes = Encoding.ASCII.GetBytes(key);

        //    var tokenDescriptor = new SecurityTokenDescriptor
        //    {
        //        Subject = new ClaimsIdentity(new[]
        //        {
        //            new Claim(ClaimTypes.Name, user),
        //            new Claim(ClaimTypes.Name, user.Username),
        //            new Claim(ClaimTypes.Email, user.Email)
        //        }),
        //        Expires = DateTime.UtcNow.AddDays(7),
        //        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature)
        //    };

        //    var token = tokenHandler.CreateToken(tokenDescriptor);
        //    return tokenHandler.WriteToken(token);
        //}

        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "salt"));
            return Convert.ToBase64String(hashedBytes);
        }

        public bool VerifyPassword(string password, string hash)
        {
            var hashedPassword = HashPassword(password);
            return hashedPassword == hash;
        }

        public Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<RegisterResponse?> RegisterAsync(RegisterRequest request)
        {
            throw new NotImplementedException();
        }

        public string GenerateJwtToken(string userName)
        {
            throw new NotImplementedException();
        }
    }
}
