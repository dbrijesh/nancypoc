using Employee.Contracts;
using Employee.Services.AuthService;
using Employee.Services.Service;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Host.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(IEmployeeService employeeService, IJwtTokenService jwtTokenService)
    {
        _employeeService = employeeService;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
        try
        {
            var employee = await _employeeService.GetEmployeeByCredentialsAsync(loginRequest.EmpId, loginRequest.Password);
            if (employee == null)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var token = _jwtTokenService.GenerateToken(employee);

            return Ok(new
            {
                token = token,
                employee = new
                {
                    empId = employee.EmpId,
                    username = employee.Username,
                    email = employee.Email,
                    role = employee.Role
                }
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred during login" });
        }
    }
}