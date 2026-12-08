namespace EmployeeManagement.Business.DTOs
{
    // Data Transfer Object for employee information.
    public class EmployeeDto
    {
        // The unique identifier of the employee.
        public int Id { get; set; }

        // The first name of the employee.
        public string Name { get; set; } = "";

        // The department of the employee.
        public string Department { get; set; } = "";

        // The salary of the employee.
        public int Salary { get; set; }
    }
}