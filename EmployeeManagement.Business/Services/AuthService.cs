using EmployeeManagement.Business.Interfaces;

namespace EmployeeManagement.Business.Services
{
    public class AuthService : IAuthService
    {
        public string? Authenticate(string username, string password)
        {
            // Implementation for authentication logic
            if (username == "admin" && password == "password")
            {
                // In a real application, you would generate a JWT or similar token here.
                return "Valid User";
            }
            return null;
        }
    }
}