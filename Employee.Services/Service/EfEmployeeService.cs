using Employee.Contracts;
using Employee.Services.Data;
using Employee.Services.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Employee.Services.Service;

public class EfEmployeeService : IEmployeeService
{
    private readonly EmployeeDbContext _context;

    public EfEmployeeService(EmployeeDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IEnumerable<EmployeeRequest>> GetAllAsync()
    {
        var employees = await _context.Employees
            .Select(e => new EmployeeRequest
            {
                EmpId = e.EmpId,
                Username = e.Username,
                Email = e.Email,
                Role = e.Role,
                CreatedAt = e.CreatedAt
            })
            .ToListAsync();

        return employees;
    }

    public async Task<EmployeeRequest?> GetEmployeeByIdAsync(int empId)
    {
        var employee = await _context.Employees
            .Where(e => e.EmpId == empId)
            .Select(e => new EmployeeRequest
            {
                EmpId = e.EmpId,
                Username = e.Username,
                Email = e.Email,
                Role = e.Role,
                CreatedAt = e.CreatedAt
            })
            .FirstOrDefaultAsync();

        return employee;
    }

    public async Task<int> CreateEmployeeAsync(EmployeeRequest request)
    {
        var hashedPassword = HashPasswordHelper.HashPassword(request.PasswordHash);
        
        var employee = new EmployeeEntity
        {
            Username = request.Username,
            PasswordHash = hashedPassword,
            Email = request.Email,
            Role = request.Role,
            CreatedAt = DateTime.UtcNow
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return employee.EmpId;
    }

    public async Task<EmployeeRequest?> GetEmployeeByCredentialsAsync(int empId, string password)
    {
        var employee = await _context.Employees
            .Where(e => e.EmpId == empId)
            .FirstOrDefaultAsync();
        
        if (employee != null && HashPasswordHelper.ValidatePassword(password, employee.PasswordHash))
        {
            return new EmployeeRequest
            {
                EmpId = employee.EmpId,
                Username = employee.Username,
                PasswordHash = employee.PasswordHash,
                Email = employee.Email,
                Role = employee.Role,
                CreatedAt = employee.CreatedAt
            };
        }
        
        return null;
    }

    public async Task<bool> UpdateEmployeeAsync(int empId, EmployeeRequest request)
    {
        var employee = await _context.Employees.FindAsync(empId);
        if (employee == null)
            return false;

        employee.Username = request.Username;
        employee.Email = request.Email;
        employee.Role = request.Role;
        
        if (!string.IsNullOrEmpty(request.PasswordHash))
        {
            employee.PasswordHash = HashPasswordHelper.HashPassword(request.PasswordHash);
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteEmployeeAsync(int empId)
    {
        var employee = await _context.Employees.FindAsync(empId);
        if (employee == null)
            return false;

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }
}