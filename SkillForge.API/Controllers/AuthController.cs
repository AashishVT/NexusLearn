using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SkillForge.Domain.Repositories;
using SkillForge.Application.Services;
using SkillForge.Application.Commands;
using SkillForge.API.Services;

namespace SkillForge.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public partial class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly JwtService _jwtService;
        private readonly SkillForge.Domain.Repositories.ITokenRepository _tokenRepository;

        public AuthController(IUserRepository userRepository, IPasswordHasher passwordHasher, JwtService jwtService, SkillForge.Domain.Repositories.ITokenRepository tokenRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _tokenRepository = tokenRepository;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CreateUserCommand command)
        {
            var existing = await _userRepository.GetByEmailAsync(command.Email);
            if (existing != null)
                return Conflict(new { message = "Email already registered" });

            var hash = _passwordHasher.Hash(command.Password);
            var user = SkillForge.Domain.Entities.User.Create(command.Email, hash, command.FirstName, command.LastName);
            await _userRepository.AddAsync(user);

            return CreatedAtAction(nameof(Register), new { id = user.UserId }, new { userId = user.UserId, email = user.Email });
        }

        [HttpPost("token")]
        public async Task<IActionResult> Token([FromBody] LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid credentials" });

            var token = _jwtService.GenerateToken(user.UserId, user.Email);

            // create refresh token
            var refreshToken = GenerateSecureToken();
            var expires = System.DateTime.UtcNow.AddDays(14);
            await _tokenRepository.CreateAsync(user.UserId, refreshToken, expires);

            return Ok(new { accessToken = token, expiresIn = 3600, refreshToken });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
        {
            var stored = await _tokenRepository.GetByTokenAsync(request.RefreshToken);
            if (stored == null || stored.Revoked || stored.Expires < System.DateTime.UtcNow)
                return Unauthorized(new { message = "Invalid or expired refresh token" });

            // rotate: revoke old and issue new
            await _tokenRepository.RevokeAsync(stored.RefreshTokenId);

            var user = await _userRepository.GetByIdAsync(stored.UserId);
            if (user == null) return Unauthorized();

            var newAccess = _jwtService.GenerateToken(user.UserId, user.Email);
            var newRefresh = GenerateSecureToken();
            var newExpires = System.DateTime.UtcNow.AddDays(14);
            await _tokenRepository.CreateAsync(user.UserId, newRefresh, newExpires);

            return Ok(new { accessToken = newAccess, refreshToken = newRefresh });
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    
    public class RefreshRequest
    {
        public string RefreshToken { get; set; }
    }

    public partial class AuthController
    {
        private static string GenerateSecureToken()
        {
            var bytes = new byte[64];
            System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);
            return System.Convert.ToBase64String(bytes).TrimEnd('=');
        }
    }
}