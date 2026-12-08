using EmployeeManagement.Data.Models;
using EmployeeManagement.Data.Interfaces;
namespace EmployeeManagement.Data.Repositories
{
    // Implements the IEmployeeRepository interface to manage employee data.
public class EmployeeRepository : EmployeeManagement.Data.Interfaces.IEmployeeRepository
    {
        // Initializes the service with a small in-memory employee collection.
        //public static List<Employee> _employees = new List<Employee>
        //{
        //    new Employee { Id = 1, Name = "Alice", Department = "HR", salary = 50000 },
        //    new Employee { Id = 2, Name = "Bob", Department = "IT", salary = 60000 },
        //    new Employee { Id = 3, Name = "Charlie", Department = "Finance", salary = 55000 }
        //};

        private readonly EmployeeManagement.Data.Context.EmployeeDbContext _context;

        public EmployeeRepository(EmployeeManagement.Data.Context.EmployeeDbContext context)
        {
            // Initialize the in-memory employee collection from the database context.
            _context = context;
        }

        // Retrieves all employees.
        public List<Employee> GetAllEmployees()
        {
            return _context.Employees.ToList();
        }

        // Finds an employee by identifier.
        public Employee? GetEmployeeById(int id)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                // Handle the case where the employee does not exist.
                throw new ArgumentException($"Employee with ID {id} does not exist.");
            }
            return employee;
        }

        // Adds a new employee to the collection.
        public void AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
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

                // Update the employee in the database context and save changes.
                _context.Employees.Update(existingEmployee);
                _context.SaveChanges();
            }

            else
            {
                // Handle the case where the employee does not exist.
                throw new ArgumentException($"Employee with ID {employee.Id} does not exist.");
            }

        }

        // Deletes an employee by identifier.
        public void DeleteEmployee(int id)
        {
            var employeeToRemove = GetEmployeeById(id);
            if (employeeToRemove != null)
            {
                _context.Employees.Remove(employeeToRemove);
            }
            _context.SaveChanges();
        }
    }
}