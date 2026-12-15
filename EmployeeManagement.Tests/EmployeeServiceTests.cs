using EmployeeManagement.Data.Models;
using EmployeeManagement.Data.Repositories;
using EmployeeManagement.Business.Services;
using Xunit;
using Moq;
using EmployeeManagement.Business.Interfaces;
using EmployeeManagement.Data.Interfaces;
using Microsoft.Extensions.Logging;


namespace EmployeeManagement.Tests;

public class EmployeeServiceTests
{
    private readonly Mock<IEmployeeRepository> _mockRepository;
    private readonly EmployeeService _service;
    private readonly Mock<ILogger<EmployeeService>> _mockLogger;

    public EmployeeServiceTests()
    {
        _mockRepository = new Mock<IEmployeeRepository>();
        _mockLogger = new Mock<ILogger<EmployeeService>>();
        _service = new EmployeeService(_mockRepository.Object, _mockLogger.Object);
    }

    //Test1 for GetAllEmployees method
    [Fact]
    public void GetAllEmployees_ReturnsAllEmployees()
    {
        // Arrange
        var employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "John Doe", Department = "HR", salary = 50000 },
            new Employee { Id = 2, Name = "Jane Smith", Department = "IT", salary = 60000 }
        };
        _mockRepository.Setup(repo => repo.GetAllEmployees()).Returns(employees);

        // Act
        var result = _service.GetAllEmployees();

        // Assert
        Assert.Equal(employees.Count, result.Count);
        Assert.Equal(employees[0].Id, result[0].Id);
        Assert.Equal(employees[1].Id, result[1].Id);

        _mockRepository.Verify(repo => repo.GetAllEmployees(), Times.Once);
    }

    //Test2 for GetEmployeeById method 
    [Fact]
    public async Task GetEmployeeById_ReturnsEmployee_WhenEmployeeExists()
    {
        // Arrange
        var employee = new Employee { Id = 1, Name = "John Doe", Department = "HR", salary = 50000 };
        _mockRepository.Setup(repo => repo.GetEmployeeByIdAsync(1)).ReturnsAsync(employee);

        // Act
        var result = await _service.GetEmployeeByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employee.Id, result.Id);
        Assert.Equal(employee.Name, result.Name);
        Assert.Equal(employee.Department, result.Department);
        Assert.Equal(employee.salary, result.salary);

        _mockRepository.Verify(repo => repo.GetEmployeeByIdAsync(1), Times.Once);
    }

    //Test3 for GetEmployeeById method when employee does not exist
    [Fact]
    public void GetEmployeeById_ThrowsKeyNotFoundException_WhenEmployeeDoesNotExist()
    {
        // Arrange
        _mockRepository.Setup(repo => repo.GetEmployeeByIdAsync(1)).ReturnsAsync((Employee?)null);

        // Act
            var result = _service.GetEmployeeByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

   // TEST 4: Add employee
        [Fact]
        public void AddEmployee_ValidEmployee_CallsRepository()
        {
            // Arrange
            var employee = new Employee
            {
                Id = 3,
                Name = "Michael",
                Department = "Finance",
                salary = 60000
            };

            // Act
            _service.AddEmployee(employee);

            // Assert
            _mockRepository.Verify(
                r => r.AddEmployee(employee),
                Times.Once);
        }

    // TEST 5: Update employee
    [Fact]
    public void UpdateEmployee_ValidEmployee_CallsRepository()
    {
        // Arrange
        var employee = new Employee
        {
            Id = 1,
            Name = "John Updated",
            Department = "Engineering",
            salary = 70000
        };

        // Act
        _service.UpdateEmployee(employee);

        // Assert
        _mockRepository.Verify(
            r => r.UpdateEmployeeAsync(employee),
            Times.Once);
    }

    // TEST 6: Delete employee
    [Fact]
    public void DeleteEmployee_ValidId_CallsRepository()
    {
        // Arrange
        int employeeId = 1;

        // Act
        _service.DeleteEmployee(employeeId);

        // Assert
        _mockRepository.Verify(
            r => r.DeleteEmployeeAsync(employeeId),
            Times.Once);
    }
    // TEST 7: Exception handling for GetAllEmployees
    [Fact]
    public void GetAllEmployees_RepositoryThrows_PropagatesException()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetAllEmployees())
            .Throws(new Exception("Database connection failed"));

        // Act & Assert
        var exception = Assert.Throws<Exception>(
            () => _service.GetAllEmployees());

        Assert.Equal(
            "Database connection failed",
            exception.Message);
    }

}