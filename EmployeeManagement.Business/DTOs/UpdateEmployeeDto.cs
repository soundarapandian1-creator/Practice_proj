using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Business.DTOs
{
    // Data Transfer Object for updating an existing employee.
    public class UpdateEmployeeDto
    {
        // The first name of the employee. This field is required.
        [Required]
        public int Id { get; set; }

        // The name of the employee. This field is required.
        [Required]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
        public string Name { get; set; } = string.Empty;

        // The department of the employee. This field is required.
        [Required]
        [StringLength(50, ErrorMessage = "Department cannot be longer than 50 characters.")]
        public string Department { get; set; } = string.Empty;

        // The salary of the employee. This field is required and must be a positive value.
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Salary must be a positive value.")]
        public int Salary { get; set; }
    }
}