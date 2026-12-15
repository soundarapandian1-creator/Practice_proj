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
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            _logger.LogInformation("Retrieving all employees from the repository.");
            return await _employeeRepository.GetAllEmployeesAsync();
        }

        public List<Employee> GetAllEmployees()
        {
            return GetAllEmployeesAsync().GetAwaiter().GetResult();
        }

        // Searches for and returns an employee matching the supplied identifier.
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            _logger.LogInformation($"Retrieving employee with ID {id} from the repository.");
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                _logger.LogWarning($"Employee with ID {id} not found in the repository.");
            }
            return employee;
        }

        // Appends a new employee to the in-memory collection.
        public async Task AddEmployeeAsync(Employee employee)
        {
            _logger.LogInformation($"Adding new employee with ID {employee.Id} to the repository.");
            await _employeeRepository.AddEmployeeAsync(employee);
        }

        // Updates the name and department of the matching employee.
        public void UpdateEmployee(Employee employee)
        {
            _logger.LogInformation($"Updating employee with ID {employee.Id} in the repository.");
            _employeeRepository.UpdateEmployeeAsync(employee).GetAwaiter().GetResult();
        }

        public Task UpdateEmployeeAsync(Employee employee)
        {
            _logger.LogInformation($"Updating employee with ID {employee.Id} in the repository.");
            _employeeRepository.UpdateEmployeeAsync(employee);
            return Task.CompletedTask;
        }

        // Removes the employee matching the supplied identifier when it exists.
        public void DeleteEmployee(int id)
        {
            _logger.LogInformation($"Deleting employee with ID {id} from the repository.");
            _employeeRepository.DeleteEmployeeAsync(id).GetAwaiter().GetResult();
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            _logger.LogInformation($"Deleting employee with ID {id} from the repository.");
            await _employeeRepository.DeleteEmployeeAsync(id);
        }
    }
}
            