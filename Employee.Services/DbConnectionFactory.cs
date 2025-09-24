using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Employee.Services;

public class DbConnectionFactory
{
    private readonly IConfiguration _configuration;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public SqlConnection CreateConnection()
    {
        var connectionString = GetConnectionString();

        try
        {
            var connection = new SqlConnection(connectionString);
            connection.Open();
            connection.Close();
            return new SqlConnection(connectionString);
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Unable to connect to database. Please check your connection string and ensure the database is accessible. Error: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"An error occurred while creating database connection: {ex.Message}", ex);
        }
    }

    public string GetConnectionString()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' is missing from configuration.");
        }

        return connectionString;
    }
}