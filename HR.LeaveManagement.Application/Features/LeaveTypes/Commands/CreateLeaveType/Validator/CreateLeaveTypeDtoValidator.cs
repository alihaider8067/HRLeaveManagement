using FluentValidation;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.CreateLeaveRequest.validator;
using HR.LeaveManagement.Application.Contracts.Persistance;


namespace HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType.Validator;

public class CreateLeaveTypeDtoValidator : AbstractValidator<CreateLeaveTypeDto>
{
    private readonly ILeaveTypeRepository _leaveTypeRepository;

    public CreateLeaveTypeDtoValidator()
    {
        Include(new ICreateLeaveTypeDtoValidator());
    }


}
