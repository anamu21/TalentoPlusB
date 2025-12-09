using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;

namespace TalentoPlus.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesPublicController : ControllerBase
{
    private readonly IEmployeeRegisterService _service;

    public EmployeesPublicController(IEmployeeRegisterService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(EmployeeRegisterRequest request)
    {
        await _service.RegisterAsync(request);
        return Ok(new { message = "Registro exitoso." });
    }
}