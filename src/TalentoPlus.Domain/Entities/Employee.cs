using TalentoPlus.Domain.Enums;

namespace TalentoPlus.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    
    // --- Personal data ---
    public string Document { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    
    public string Address { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Email { get; set; } = string.Empty;
    
    // --- Job information ---
    public string Position { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime? HireDate { get; set; }
    
    public EmployeeStatus Status { get; set; }
    public EducationLevel EducationLevel { get; set; }
    
    public string? ProfessionalProfile { get; set; }
    
    // --- Assigned department ---
    public int DepartmentId { get; set; }
    public Department? Department { get; set; } = default!;
}