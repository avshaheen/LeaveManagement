using FluentValidation;
using LeaveManagement.Web.Domain.Entities;

namespace LeaveManagement.Web.Application.Validators;

public class LeaveRequestValidator : AbstractValidator<LeaveRequest>
{
    public LeaveRequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.StartDate).LessThanOrEqualTo(x => x.EndDate);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}
