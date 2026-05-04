using Microsoft.AspNetCore.Mvc;
using MoviesApp.Services;
using MoviesApp.Models;
using System.ComponentModel.DataAnnotations;
using MoviesApp.DTOs;
using System;

namespace MoviesApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) => _authService = authService;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var roleInput = dto.Role?.Trim();
            if (string.IsNullOrEmpty(roleInput)) roleInput = "User";

            string? normalizedRole = roleInput.Equals("Admin", StringComparison.OrdinalIgnoreCase) ? "Admin"
                : roleInput.Equals("User", StringComparison.OrdinalIgnoreCase) ? "User"
                : null;

            if (normalizedRole == null)
                return BadRequest(new { message = "Role must be either 'User' or 'Admin'." });

            await _authService.RegisterAsync(dto.Username, dto.Password, normalizedRole);
            return Ok(new { message = "Registered" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto.Username, dto.Password);
            if (token == null) return Unauthorized();
            return Ok(new { token });
        }
    }
}
