using LeaveManagement.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Web.Infrastructure.Persistence;

public class LeaveDbContext : DbContext
{
    public LeaveDbContext(DbContextOptions<LeaveDbContext> options) : base(options) {}
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Keep the existing column name so no new migration is needed.
        modelBuilder.Entity<Employee>()
            .Property(e => e.PasswordHash)
            .HasColumnName("Password");
    }
}
