using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Business.DTOs
{
    // Data Transfer Object for user login credentials.
    public class LoginDto
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}