using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Enums;
using TalentoPlus.Infrastructure.Data;
using TalentoPlus.Infrastructure.Identity;

namespace TalentoPlus.Infrastructure.Services;

public class EmployeeRegisterService : IEmployeeRegisterService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSender _emailSender;
    
    public EmployeeRegisterService(AppDbContext context,
        UserManager<ApplicationUser> userManager,
        IEmailSender emailSender)
    {
        _context = context;
        _userManager = userManager;
        _emailSender = emailSender;
    }

    public async Task RegisterAsync(EmployeeRegisterRequest request)
    {
        var deptExists = await _context.Departments.AnyAsync(d => d.Id == request.DepartmentId);
        if (!deptExists) throw new Exception("Department not found");
        
        var exists = await _context.Employees
            .AnyAsync(e=> e.Document == request.Document || e.Email == request.Email);
        if (exists) throw new Exception("Employee already exists");

        var employee = new Employee
        {
            Document = request.Document,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            
            BirthDate = DateTime.UtcNow,
            Address = "Pendiente",
            Phone = "Pendiente",
            Position = "Pendiente",
            Salary = 0,
            HireDate = DateTime.UtcNow,
            Status = EmployeeStatus.Active,
            EducationLevel = EducationLevel.Technical,
            ProfessionalProfile = null,
            
            DepartmentId = request.DepartmentId
            
        };
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            EmployeeId = employee.Id
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new Exception(string.Join(" | ", result.Errors.Select(e => e.Description)));

        await _emailSender.SendAsync(
            request.Email,
            "Bienvenido a TalentoPlus",
            "Tu registro fue exitoso. Ya podrás autenticarte cuando estés habilitado."
        );
        
    }
}
