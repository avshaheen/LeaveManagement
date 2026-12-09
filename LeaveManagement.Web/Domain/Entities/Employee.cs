namespace LeaveManagement.Web.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;

    // Stores a salted PBKDF2 hash (ASP.NET Core Identity PasswordHasher), never the plain password.
    // Mapped to the existing "Password" column in LeaveDbContext.
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "Employee";
}
