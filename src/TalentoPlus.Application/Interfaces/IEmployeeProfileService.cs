namespace TalentoPlus.Application.Interfaces;

public interface IEmployeeProfileService
{
    Task<object> GetMeAsync(string userId);
    Task<byte[]> GetMyCvAsync(string userId);
}