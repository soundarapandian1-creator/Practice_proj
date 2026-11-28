using EmployeeManagement.Data.Models;
using EmployeeManagement.Data.Repositories;
using EmployeeManagement.Business.Services;
using Xunit;


namespace EmployeeManagement.Tests;

public class EmployeeServiceTests
{
    [Fact]
    // Provides a placeholder test method for future test implementation.
    public void GetAllEmployees_ShouldReturnEmployees()
    {
        var repository = new EmployeeRepository();
        var service = new EmployeeService(repository);

        var employees = service.GetAllEmployees();

       var initialCount = service.GetAllEmployees().Count;

    // Act
        service.AddEmployee(new Employee
        {
            Id = 100,
            Name = "Maruthan",
            Department = "Engineering"
        });

        var newCount = service.GetAllEmployees().Count;

        // Assert
        Assert.Equal(initialCount + 1, newCount);

    }   
}
