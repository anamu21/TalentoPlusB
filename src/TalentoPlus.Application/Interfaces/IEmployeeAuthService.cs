using TalentoPlus.Application.DTOs;

namespace TalentoPlus.Application.Interfaces;

public interface IEmployeeAuthService
{
    Task<AuthResponse> LoginAsync(EmployeeLoginRequest request);
}