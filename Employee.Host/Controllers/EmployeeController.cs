using Employee.Contracts;
using Employee.Services.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Host.Controllers;

[ApiController]
[Route("employees")]
[Authorize]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllEmployees()
    {
        try
        {
            var employees = await _employeeService.GetAllAsync();
            return Ok(employees);
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving employees" });
        }
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> GetEmployeeById(int id)
    {
        try
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            return Ok(employee);
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving employee" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateEmployee([FromBody] EmployeeRequest employeeRequest)
    {
        try
        {
            if (string.IsNullOrEmpty(employeeRequest.PasswordHash))
            {
                return BadRequest(new { message = "Password is required" });
            }

            var createdEmpId = await _employeeService.CreateEmployeeAsync(employeeRequest);
            employeeRequest.EmpId = createdEmpId;
            employeeRequest.PasswordHash = string.Empty; // Don't return password hash

            return CreatedAtAction(nameof(GetEmployeeById), new { id = createdEmpId }, employeeRequest);
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while creating employee" });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeRequest employeeRequest)
    {
        try
        {
            var updated = await _employeeService.UpdateEmployeeAsync(id, employeeRequest);
            if (!updated)
            {
                return NotFound(new { message = "Employee not found" });
            }

            return NoContent();
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while updating employee" });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        try
        {
            var deleted = await _employeeService.DeleteEmployeeAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = "Employee not found" });
            }

            return NoContent();
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while deleting employee" });
        }
    }
}