using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TalentoPlus.Application.Interfaces;

namespace TalentoPlus.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/employees/me")]
public class EmployeesMeController : ControllerBase
{
    private readonly IEmployeeProfileService _service;

    public EmployeesMeController(IEmployeeProfileService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetMe()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var me = await _service.GetMeAsync(userId);
        return Ok(me);
    }
    
    [HttpGet("cv")]
    public async Task<IActionResult> GetMyCv()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var pdf = await _service.GetMyCvAsync(userId);

        return File(pdf, "application/pdf", "HojaDeVida.pdf");
    }
}