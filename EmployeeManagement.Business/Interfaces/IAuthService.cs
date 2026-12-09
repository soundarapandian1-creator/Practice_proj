using EmployeeManagement.Business.DTOs;

namespace EmployeeManagement.Business.Interfaces
{
    public interface IAuthService
    {
        AuthResultDto? Authenticate(string username, string password);
    }
}