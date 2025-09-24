using System.Text;
using Employee.Services;
using Employee.Services.AuthService;
using Employee.Services.Service;
using Employee.Services.Data;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Employee API", Version = "v1" });
    
    // Add JWT authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Add JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret is missing");
var key = Encoding.UTF8.GetBytes(jwtSecret);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Configure database based on environment
var useInMemoryDatabase = builder.Configuration.GetValue<bool>("UseInMemoryDatabase");

if (useInMemoryDatabase)
{
    // Use in-memory database for testing
    builder.Services.AddDbContext<EmployeeDbContext>(options =>
        options.UseInMemoryDatabase("EmployeeTestDb"));
    builder.Services.AddScoped<IEmployeeService, EfEmployeeService>();
}
else
{
    // Use SQL Server for production
    builder.Services.AddScoped<DbConnectionFactory>();
    builder.Services.AddScoped<IEmployeeService, EmployeeService>();
}

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

var app = builder.Build();

// Initialize in-memory database with seed data
if (useInMemoryDatabase)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
    await SeedInMemoryDatabase(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Seed method for in-memory database
static async Task SeedInMemoryDatabase(EmployeeDbContext context)
{
    if (await context.Employees.AnyAsync())
        return; // Database already seeded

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
    await context.SaveChangesAsync();
}

// Make Program class accessible for integration tests
public partial class Program { }