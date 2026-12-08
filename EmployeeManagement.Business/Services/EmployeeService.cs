using EmployeeManagement.Data.Models;
using EmployeeManagement.Data.Interfaces;
using Microsoft.Extensions.Logging;


namespace EmployeeManagement.Business.Services
{
    public class EmployeeService : EmployeeManagement.Business.Interfaces.IEmployeeService
    {
        // Initializes the service with a small in-memory employee collection.
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(IEmployeeRepository employeeRepository, ILogger<EmployeeService> logger)
        {
            _employeeRepository = employeeRepository;
            _logger = logger;
        }

        // Returns all employees currently stored by the service.
        public List<Employee> GetAllEmployees()
        {
            return _employeeRepository.GetAllEmployees();
        }

        // Searches for and returns an employee matching the supplied identifier.
        public Employee? GetEmployeeById(int id)
        {
            return _employeeRepository.GetEmployeeById(id);
        }

        // Appends a new employee to the in-memory collection.
        public void AddEmployee(Employee employee)
        {
            _employeeRepository.AddEmployee(employee);
        }

        // Updates the name and department of the matching employee.
        public void UpdateEmployee(Employee employee)
        {
            _employeeRepository.UpdateEmployee(employee);
        }

        // Removes the employee matching the supplied identifier when it exists.
        public void DeleteEmployee(int id)
        {
            _employeeRepository.DeleteEmployee(id);
        }
    }
}
            