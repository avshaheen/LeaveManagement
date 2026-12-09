using LeaveManagement.Web.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Web.Infrastructure.Persistence;

public static class DbSeeder
{
    // Applies pending migrations and creates demo accounts with hashed passwords
    // the first time the app runs against an empty database.
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LeaveDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Employee>>();

        await db.Database.MigrateAsync();

        if (await db.Employees.AnyAsync()) return;

        var demoUsers = new[]
        {
            (Email: "manager@test.com", Password: "Manager@123", Role: "Manager"),
            (Email: "employee@test.com", Password: "Employee@123", Role: "Employee")
        };

        foreach (var (email, password, role) in demoUsers)
        {
            var employee = new Employee { Email = email, Role = role };
            employee.PasswordHash = hasher.HashPassword(employee, password);
            db.Employees.Add(employee);
        }

        await db.SaveChangesAsync();
    }
}
