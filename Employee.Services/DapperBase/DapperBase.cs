using Dapper;
using Microsoft.Data.SqlClient;

namespace Employee.Services.DapperBase;

public class DapperBase
{
    private readonly DbConnectionFactory _connectionFactory;

    public DapperBase(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        return await connection.QueryAsync<T>(sql, parameters);
    }

    protected async Task<T?> QuerySingleOrDefaultAsync<T>(string sql, object? parameters = null)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        return await connection.QuerySingleOrDefaultAsync<T>(sql, parameters);
    }

    protected async Task<int> ExecuteAsync(string sql, object? parameters = null)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        return await connection.ExecuteAsync(sql, parameters);
    }

    protected async Task<T> ExecuteScalarAsync<T>(string sql, object? parameters = null)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        return await connection.ExecuteScalarAsync<T>(sql, parameters);
    }

    public async Task<T?> QuerySingleOrDefaultPublicAsync<T>(string sql, object? parameters = null)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        return await connection.QuerySingleOrDefaultAsync<T>(sql, parameters);
    }
}