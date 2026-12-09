using EmployeeManagement.Business.DTOs;
using EmployeeManagement.Business.Interfaces;

namespace EmployeeManagement.Business.Services
{
    public class AuthService : IAuthService
    {
        public AuthResultDto? Authenticate(string username, string password)
        {
            // Implementation for authentication logic
            if (password != "password")
            {
                return null;
            }

            var role = username.ToLower() switch
            {
                "admin" => "Admin",
                _ => "User"
            };

            return new AuthResultDto
            {
                Username = username,
                Role = role
            };
        }
    }
}