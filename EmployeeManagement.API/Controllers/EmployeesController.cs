using EmployeeManagement.Data.Models;
using EmployeeManagement.Business.Services;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Business.Interfaces;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
       

        // Initializes the controller with the employee service used by all action methods.
        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        // Retrieves and returns every employee.
        public ActionResult<List<Employee>> GetAllEmployees()
        {
            var employees = _employeeService.GetAllEmployees();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        // Finds an employee by identifier and returns it or a 404 response.
        public ActionResult<Employee> GetEmployeeById(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPost]
        // Adds a new employee and returns its created location and representation.
        public ActionResult AddEmployee(Employee employee)
        {
            _employeeService.AddEmployee(employee);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        [HttpPut]
        // Updates an existing employee and returns a no-content response.
        public ActionResult UpdateEmployee(Employee employee)
        {
            _employeeService.UpdateEmployee(employee);
            return NoContent();
        }

        [HttpDelete("{id}")]
        // Deletes the employee with the specified identifier and returns no content.
        public ActionResult DeleteEmployee(int id)
        {
            _employeeService.DeleteEmployee(id);
            return NoContent();
        }
    }
}