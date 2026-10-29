using FluentValidation;
using FluentValidation.Internal;
using HR.LeaveManagement.Application.Contracts.Persistance;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.UpdateLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.CreateLeaveRequest.validator;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType.Validator;


namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.CreateLeaveAllocation.Validator
{
    public class CreateLeaveAllocationDtoValidator : AbstractValidator<CreateLeaveAllocationDto>
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;

        public CreateLeaveAllocationDtoValidator(ILeaveTypeRepository leaveTypeRepository)
        {
            _leaveTypeRepository = leaveTypeRepository;

            Include(new ICreateLeaveAllocationDtoValidator(_leaveTypeRepository));
        }

        public bool IsValid { get; internal set; }

        internal async Task ValidateAsync(UpdateLeaveAllocationDto? leaveAllocationDto, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        private void Include(ICreateLeaveAllocationDtoValidator createLeaveAllocationDtoValidator)
        {
            throw new NotImplementedException();
        }
    }
}
