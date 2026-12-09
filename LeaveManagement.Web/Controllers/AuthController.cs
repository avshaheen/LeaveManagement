using LeaveManagement.Web.Application.Models;
using LeaveManagement.Web.Application.Services;
using LeaveManagement.Web.Domain.Entities;
using LeaveManagement.Web.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly LeaveDbContext _db;
    private readonly JwtService _jwt;
    private readonly IPasswordHasher<Employee> _passwordHasher;

    public AuthController(LeaveDbContext db, JwtService jwt, IPasswordHasher<Employee> passwordHasher)
    {
        _db = db;
        _jwt = jwt;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest login)
    {
        var user = await _db.Employees.FirstOrDefaultAsync(x => x.Email == login.Email);
        if (user == null) return Unauthorized("Invalid credentials");

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);
        if (result == PasswordVerificationResult.Failed) return Unauthorized("Invalid credentials");

        // Upgrade the stored hash if the hashing algorithm/iteration count has changed.
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, login.Password);
            await _db.SaveChangesAsync();
        }

        var token = _jwt.GenerateToken(user);
        return Ok(new { token, role = user.Role });
    }
}
