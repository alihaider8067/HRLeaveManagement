using FluentValidation;
using HR.LeaveManagement.Application.Contracts.Persistance;


namespace HR.LeaveManagement.Application.Features.LeaveTypes.Commands.UpdateLeaveType.Validator;

public class IUpdateLeaveTypeDtoValidator : AbstractValidator<UpdateLeaveTypeDto>
{
    public IUpdateLeaveTypeDtoValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty().WithMessage("{PropertyName} is required.")
            .NotNull()
            .MaximumLength(50).WithMessage("{PropertyName} must not exceed {ComparisonValue} characters.");

        RuleFor(p => p.DefaultDays)
            .NotEmpty().WithMessage("{PropertyName} is required.")
            .GreaterThan(0).WithMessage("{PropertyName} must be at least 1.")
            .LessThan(100).WithMessage("{PropertyName} must be less than {ComparisonValue}.");
    }
}
