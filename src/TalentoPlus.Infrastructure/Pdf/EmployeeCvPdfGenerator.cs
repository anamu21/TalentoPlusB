using QuestPDF.Fluent;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Infrastructure.Pdf;

public interface IEmployeeCvPdfGenerator
{
    byte[] Generate(Employee employee);
}

public class EmployeeCvPdfGenerator : IEmployeeCvPdfGenerator
{
    public byte[] Generate(Employee employee)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Header()
                    .Text("Hoja de Vida - TalentoPlus")
                    .FontSize(18)
                    .SemiBold();

                page.Content().Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Text($"Nombre: {employee.FirstName} {employee.LastName}");
                    col.Item().Text($"Documento: {employee.Document}");
                    col.Item().Text($"Email: {employee.Email}");
                    col.Item().Text($"Teléfono: {employee.Phone}");
                    col.Item().Text($"Dirección: {employee.Address}");
                    col.Item().Text($"Fecha nacimiento: {employee.BirthDate:yyyy-MM-dd}");

                    col.Item().LineHorizontal(1);

                    col.Item().Text("Información laboral").FontSize(14).SemiBold();
                    col.Item().Text($"Cargo: {employee.Position}");
                    col.Item().Text($"Salario: {employee.Salary:N0}");
                    col.Item().Text($"Fecha ingreso: {employee.HireDate:yyyy-MM-dd}");
                    col.Item().Text($"Estado: {employee.Status}");
                    col.Item().Text($"Nivel educativo: {employee.EducationLevel}");

                    col.Item().LineHorizontal(1);

                    col.Item().Text("Perfil profesional").FontSize(14).SemiBold();
                    col.Item().Text(employee.ProfessionalProfile ?? "No registrado");

                    col.Item().LineHorizontal(1);

                    col.Item().Text($"Departamento: {employee.Department.Name}");
                });

                page.Footer()
                    .AlignCenter()
                    .Text("Generado por TalentoPlus");
            });
        }).GeneratePdf();
    }
}