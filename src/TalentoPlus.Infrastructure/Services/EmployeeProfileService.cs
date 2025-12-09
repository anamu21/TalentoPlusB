using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Infrastructure.Data;
using TalentoPlus.Infrastructure.Identity;
using TalentoPlus.Infrastructure.Pdf;

namespace TalentoPlus.Infrastructure.Services;

public class EmployeeProfileService : IEmployeeProfileService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmployeeCvPdfGenerator _pdf;

    public EmployeeProfileService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        IEmployeeCvPdfGenerator pdf)
    {
        _context = context;
        _userManager = userManager;
        _pdf = pdf;
    }

    public async Task<object> GetMeAsync(string userId)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user?.EmployeeId is null) throw new Exception("Empleado no asociado.");

        var employee = await _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == user.EmployeeId);

        if (employee is null) throw new Exception("Empleado no encontrado.");

        return new
        {
            employee.Document,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            employee.Position,
            employee.Salary,
            employee.HireDate,
            Status = employee.Status.ToString(),
            EducationLevel = employee.EducationLevel.ToString(),
            Department = employee.Department.Name
        };
    }

    public async Task<byte[]> GetMyCvAsync(string userId)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user?.EmployeeId is null) throw new Exception("Empleado no asociado.");

        var employee = await _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == user.EmployeeId);

        if (employee is null) throw new Exception("Empleado no encontrado.");

        return _pdf.Generate(employee);
    }
}