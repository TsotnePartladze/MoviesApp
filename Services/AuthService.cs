using MoviesApp.Interfaces;
using MoviesApp.Models;

namespace MoviesApp.Services
{
    public interface IAuthService 
    {
        Task RegisterAsync(string username, string password, string role = "User");
        Task<string?> LoginAsync(string username, string password);
    }

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly ITokenService _tokenService;
        private readonly IPasswordHasher _hasher;

        public AuthService(IUserRepository users, ITokenService tokenService, IPasswordHasher hasher)
        {
            _users = users;
            _tokenService = tokenService;
            _hasher = hasher;
        }

        public async Task RegisterAsync(string username, string password, string role = "User")
        {
            var user = new User
            {
                Username = username,
                PasswordHash = _hasher.Hash(password),
                Role = role
            };
            await _users.AddAsync(user);
        }

        public async Task<string?> LoginAsync(string username, string password)
        {
            var user = await _users.GetByUsernameAsync(username);
            if (user == null || !_hasher.Verify(password, user.PasswordHash)) return null;
            return _tokenService.GenerateToken(user);
        }
    }
}
