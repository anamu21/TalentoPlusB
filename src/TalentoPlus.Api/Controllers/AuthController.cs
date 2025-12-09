using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Infrastructure.Auth;
using TalentoPlus.Infrastructure.Data;
using TalentoPlus.Infrastructure.Identity;

namespace TalentoPlus.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenGenerator _jwt;

    public AuthController(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        IJwtTokenGenerator jwt)
    {
        _context = context;
        _userManager = userManager;
        _jwt = jwt;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(EmployeeLoginRequest request)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Document == request.Document && e.Email == request.Email);

        if (employee is null) return Unauthorized();

        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.EmployeeId == employee.Id);

        if (user is null) return Unauthorized();

        var ok = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!ok) return Unauthorized();

        return Ok(new AuthResponse { Token = _jwt.Generate(user) });
    }
}