using Microsoft.AspNetCore.Identity;

namespace TalentoPlus.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public int? EmployeeId { get; set; }
}