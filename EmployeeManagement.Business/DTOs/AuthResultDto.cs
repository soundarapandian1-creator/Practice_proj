using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Business.DTOs
{
    // Data Transfer Object for the result of an authentication attempt.
    public class AuthResultDto
    {
        public string? Username { get; set; } = string.Empty;

        public string? Role { get; set; } = string.Empty;
    }
}