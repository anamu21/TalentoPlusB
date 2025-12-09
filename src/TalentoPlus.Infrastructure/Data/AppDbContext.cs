using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Infrastructure.Identity;

namespace TalentoPlus.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Department>()
            .HasIndex(d => d.Name)
            .IsUnique();
        
        builder.Entity<Employee>()
            .HasIndex(e => e.Document)
            .IsUnique();
        
        builder.Entity<Employee>()
            .HasIndex(e => e.Email)
            .IsUnique();

        builder.Entity<Employee>()
            .Property(e => e.Salary)
            .HasPrecision(18, 2);
        
        builder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Contabilidad" },
            new Department { Id = 2, Name = "Logística" },
            new Department { Id = 3, Name = "Marketing" },
            new Department { Id = 4, Name = "Operaciones" },
            new Department { Id = 5, Name = "Recursos Humanos" },
            new Department { Id = 6, Name = "Tecnología" },
            new Department { Id = 7, Name = "Ventas" }
        );
    }
}