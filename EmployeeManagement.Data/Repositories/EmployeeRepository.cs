using EmployeeManagement.Data.Models;
using EmployeeManagement.Data.Interfaces;
namespace EmployeeManagement.Data.Repositories
{
    // Implements the IEmployeeRepository interface to manage employee data.
public class EmployeeRepository : EmployeeManagement.Data.Interfaces.IEmployeeRepository
    {
        // Initializes the service with a small in-memory employee collection.
        public static List<Employee> _employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Alice", Department = "HR", salary = 50000 },
            new Employee { Id = 2, Name = "Bob", Department = "IT", salary = 60000 },
            new Employee { Id = 3, Name = "Charlie", Department = "Finance", salary = 55000 }
        };

        // Retrieves all employees.
        public List<Employee> GetAllEmployees()
        {
            return _employees;
        }

        // Finds an employee by identifier.
        public Employee? GetEmployeeById(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }

        // Adds a new employee to the collection.
        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
        }

        // Updates an existing employee's information.
        public void UpdateEmployee(Employee employee)
        {
            var existingEmployee = GetEmployeeById(employee.Id);
            if (existingEmployee != null)
            {
                existingEmployee.Name = employee.Name;
                existingEmployee.Department = employee.Department;
                existingEmployee.salary = employee.salary;
            }
        }

        // Deletes an employee by identifier.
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