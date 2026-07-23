using System.Threading.Tasks;
using StudentManagement.Core.DTOs;

namespace StudentManagement.Core.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
}
