using DraftTeam.Data;
using DraftTeam.DTOs;
using DraftTeam.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DraftTeam.Services
{
    
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthService(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> Register(RegisterDto dto)
        {
            var existingUser = await _context.Users.AnyAsync(u => u.Username == dto.Username);

            if (existingUser)
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Username already exists"
                };

            var hasher = new PasswordHasher<User>();
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Player");
            var user = new User
            {
                Username = dto.Username,
                RoleId = role.Id
            };
            user.PasswordHash = hasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                Success = true,
                Message = "User registered"
            };
        }

        public async Task<AuthResponseDto> Login(LoginDto dto)
        {
            var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (user == null)
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid credentials"
                };

            var hasher = new PasswordHasher<User>();

            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid credentials"
                };

            string token = _tokenService.GenerateToken(user);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful",
                Token = token
            };
        }
    }
}
