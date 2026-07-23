using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.Core.DTOs;
using StudentManagement.Core.Entities;
using StudentManagement.Core.Exceptions;
using StudentManagement.Core.Interfaces;

namespace StudentManagement.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        var userRepository = _unitOfWork.Repository<User>();

        // Check if username already exists
        var existingUserByUsername = await userRepository.FindAsync(u => u.Username == registerDto.Username);
        if (existingUserByUsername != null)
        {
            throw new BadRequestException("Username is already taken");
        }

        // Check if email already exists
        var existingUserByEmail = await userRepository.FindAsync(u => u.Email == registerDto.Email);
        if (existingUserByEmail != null)
        {
            throw new BadRequestException("Email is already registered");
        }

        // Hash password
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

        var user = new User
        {
            Username = registerDto.Username,
            Email = registerDto.Email,
            PasswordHash = passwordHash
        };

        await userRepository.AddAsync(user);
        await _unitOfWork.CompleteAsync();

        var token = GenerateJwtToken(user);

        return new AuthResponseDto(user.Id, user.Username, user.Email, token);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        var userRepository = _unitOfWork.Repository<User>();

        // Find user by username or email
        var user = await userRepository.FindAsync(u => 
            u.Username == loginDto.UsernameOrEmail || u.Email == loginDto.UsernameOrEmail);

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid username/email or password");
        }

        var token = GenerateJwtToken(user);

        return new AuthResponseDto(user.Id, user.Username, user.Email, token);
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT Secret Key is not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["DurationInMinutes"] ?? "60")),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
