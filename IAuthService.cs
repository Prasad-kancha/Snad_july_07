using EmployeeAuthSystem.API.DTOs;

namespace EmployeeAuthSystem.API.Services.Interfaces
{
    public interface IAuthService
    {
        
        Task<UserResponseDto>  RegisterAsync(RegisterRequestDto dto);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    }
}
