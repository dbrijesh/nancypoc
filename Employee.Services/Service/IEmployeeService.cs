using Employee.Contracts;

namespace Employee.Services.Service;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeRequest>> GetAllAsync();
    Task<EmployeeRequest?> GetEmployeeByIdAsync(int empId);
    Task<int> CreateEmployeeAsync(EmployeeRequest request);
    Task<EmployeeRequest?> GetEmployeeByCredentialsAsync(int empId, string password);
}