using AutoMapper;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.UpdateLeaveAllocation.Validator;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.UpdateLeaveType.Validator;
using HR.LeaveManagement.Application.Contracts.Persistance;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.UpdateLeaveAllocation
{
   
    public class UpdateLeaveAllocationCommandHandler : IRequestHandler<UpdateLeaveAllocationCommand, Unit>
    {
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;

        public UpdateLeaveAllocationCommandHandler(
            ILeaveTypeRepository leaveTypeRepository,
            ILeaveAllocationRepository leaveAllocationRepository, IMapper mapper)
        {
            _leaveTypeRepository = leaveTypeRepository;
            _leaveAllocationRepository = leaveAllocationRepository;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(UpdateLeaveAllocationCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateLeaveAllocationDtoValidator(_leaveTypeRepository);
            var validatorresult = await validator.ValidateAsync(request.LeaveAllocationDto);
            if (validatorresult.IsValid == false)
            {
                throw new ValidationException(validatorresult);
            }
            var leavetype = await _leaveAllocationRepository
             .GetAsyncById(request.LeaveAllocationDto.Id);
            _mapper.Map(request.LeaveAllocationDto, leavetype);
            await _leaveAllocationRepository.UpdateAsync(leavetype);
            return Unit.Value;
        }
    }
}
