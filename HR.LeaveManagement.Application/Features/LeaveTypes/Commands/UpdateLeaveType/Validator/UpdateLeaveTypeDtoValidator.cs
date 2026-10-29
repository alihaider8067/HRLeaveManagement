using FluentValidation;

using HR.LeaveManagement.Application.Contracts.Persistance;


namespace HR.LeaveManagement.Application.Features.LeaveTypes.Commands.UpdateLeaveType.Validator
{
    public class UpdateLeaveTypeDtoValidator : AbstractValidator<UpdateLeaveTypeDto>
    {
        public UpdateLeaveTypeDtoValidator()
        {
            Include(new IUpdateLeaveTypeDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} must be present");
        }

       


    }
}
