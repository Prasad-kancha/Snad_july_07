using EmployeeAuthSystem.API.DTOs;
using EmployeeAuthSystem.API.Models;

namespace EmployeeAuthSystem.API.Services.Interfaces
{
    public interface IJwtService
    {
        LoginResponseDto GenerateToken(User user);
    }
}
