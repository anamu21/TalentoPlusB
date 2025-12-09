using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Infrastructure.Auth;
using TalentoPlus.Infrastructure.Data;
using TalentoPlus.Infrastructure.Identity;

namespace TalentoPlus.Infrastructure.Services;

public class EmployeeAuthService : IEmployeeAuthService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenGenerator _jwt;

    public EmployeeAuthService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        IJwtTokenGenerator jwt)
    {
        _context = context;
        _userManager = userManager;
        _jwt = jwt;
    }

    public async Task<AuthResponse> LoginAsync(EmployeeLoginRequest request)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Document == request.Document && e.Email == request.Email);

        if (employee is null)
            throw new Exception("Invalid credentials");

        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.EmployeeId == employee.Id);

        if (user is null)
            throw new Exception("User not found");

        var ok = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!ok)
            throw new Exception("Invalid credentials");

        return new AuthResponse { Token = _jwt.Generate(user) };
    }
}
