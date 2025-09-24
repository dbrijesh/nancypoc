using System.Text.Json.Serialization;

namespace Employee.Contracts;

public class EmployeeRequest
{
    public int EmpId { get; set; }
    
    public string Username { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    
    public string Role { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("Password")]
    public string PasswordHash { get; set; } = string.Empty;
}