//using FluentValidation;

//namespace HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType;

//public class CreateLeaveTypeDtoValidator : AbstractValidator<CreateLeaveTypeDto>
//{
//    public CreateLeaveTypeDtoValidator()
//    {
//        RuleFor(p => p.Name)
//            .NotEmpty().WithMessage("{PropertyName} is required.")
//            .NotNull()
//            .MaximumLength(50).WithMessage("{PropertyName} must not exceed {ComparisonValue} characters.");

//        RuleFor(p => p.DefaultDays)
//            .NotEmpty().WithMessage("{PropertyName} is required.")
//            .GreaterThan(0).WithMessage("{PropertyName} must be a positive number.")
//            .LessThan(100).WithMessage("{PropertyName} must not exceed {ComparisonValue} days.");

       
//    }


//}
