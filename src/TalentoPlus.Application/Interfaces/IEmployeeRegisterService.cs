using TalentoPlus.Application.DTOs;

namespace TalentoPlus.Application.Interfaces;

public interface IEmployeeRegisterService
{
    Task RegisterAsync(EmployeeRegisterRequest request);
}