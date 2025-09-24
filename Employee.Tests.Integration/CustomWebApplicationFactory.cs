using Employee.Services.Data;
using Employee.Services.Service;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Employee.Tests.Integration;

public class CustomWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup> where TStartup : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration
            services.RemoveAll(typeof(DbContextOptions<EmployeeDbContext>));
            services.RemoveAll(typeof(EmployeeDbContext));
            
            // Add a database context using an in-memory database for testing
            services.AddDbContext<EmployeeDbContext>(options =>
            {
                options.UseInMemoryDatabase($"InMemoryDbForTesting_{Guid.NewGuid()}");
            });

            // Ensure we use the EF service for tests
            services.RemoveAll(typeof(IEmployeeService));
            services.AddScoped<IEmployeeService, EfEmployeeService>();

            // Build the service provider
            var sp = services.BuildServiceProvider();

            // Create a scope to obtain a reference to the database context
            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<EmployeeDbContext>();

            // Ensure the database is created
            db.Database.EnsureCreated();

            // Seed the database with test data
            SeedTestData(db);
        });
    }

    private static void SeedTestData(EmployeeDbContext context)
    {
        if (context.Employees.Any())
            return;

        var employees = new[]
        {
            new Employee.Services.Data.Entities.EmployeeEntity
            {
                Username = "admin",
                PasswordHash = Employee.Contracts.HashPasswordHelper.HashPassword("admin123"),
                Email = "admin@company.com",
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            },
            new Employee.Services.Data.Entities.EmployeeEntity
            {
                Username = "john.doe",
                PasswordHash = Employee.Contracts.HashPasswordHelper.HashPassword("password123"),
                Email = "john.doe@company.com",
                Role = "Employee",
                CreatedAt = DateTime.UtcNow
            },
            new Employee.Services.Data.Entities.EmployeeEntity
            {
                Username = "jane.smith",
                PasswordHash = Employee.Contracts.HashPasswordHelper.HashPassword("password123"),
                Email = "jane.smith@company.com",
                Role = "Employee",
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Employees.AddRange(employees);
        context.SaveChanges();
    }
}