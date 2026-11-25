using EmployeeManagement.Business.Models;
namespace EmployeeManagement.Business.Services
{
    public class EmployeeService
    {
        private readonly List<Employee> _employees;

        // Initializes the service with a small in-memory employee collection.
        public EmployeeService()
        {
            _employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "John Doe", Department = "HR" },
                new Employee { Id = 2, Name = "Jane Smith", Department = "IT" },
                new Employee { Id = 3, Name = "Mike Johnson", Department = "Finance" }
            };
        }

        // Returns all employees currently stored by the service.
        public List<Employee> GetAllEmployees()
        {
            return _employees;
        }

        // Searches for and returns an employee matching the supplied identifier.
        public Employee? GetEmployeeById(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }

        // Appends a new employee to the in-memory collection.
        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
        }

        // Updates the name and department of the matching employee.
        public void UpdateEmployee(Employee employee)
        {
            var existingEmployee = GetEmployeeById(employee.Id);
            if (existingEmployee != null)
            {
                existingEmployee.Name = employee.Name;
                existingEmployee.Department = employee.Department;
            }
        }

        // Removes the employee matching the supplied identifier when it exists.
        public void DeleteEmployee(int id)
        {
            var employeeToRemove = GetEmployeeById(id);
            if (employeeToRemove != null)
            {
                _employees.Remove(employeeToRemove);
            }
        }
    }
}