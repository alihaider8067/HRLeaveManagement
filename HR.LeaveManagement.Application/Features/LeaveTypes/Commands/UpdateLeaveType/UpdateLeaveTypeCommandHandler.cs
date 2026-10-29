using AutoMapper;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.UpdateLeaveType.Validator;
using HR.LeaveManagement.Application.Contracts.Persistance;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveTypes.Commands.UpdateLeaveType;

public class UpdateLeaveTypeCommandHandler : IRequestHandler<UpdateLeaveTypeCommand, Unit>
{
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly IMapper _mapper;
    public UpdateLeaveTypeCommandHandler(ILeaveTypeRepository leaveTypeRepository, IMapper mapper)
    {
        _leaveTypeRepository = leaveTypeRepository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateLeaveTypeCommand request, CancellationToken cancellationToken)
    {

        var validator = new UpdateLeaveTypeDtoValidator();
        var validatorResult = await validator.ValidateAsync(request.LeaveTypeDto);
        if(validatorResult.IsValid == false)
        {
            throw new ValidationException(validatorResult);
        }
      var leavetype = await _leaveTypeRepository.GetAsyncById(request.LeaveTypeDto.Id);
        _mapper.Map(request.LeaveTypeDto, leavetype);
        await _leaveTypeRepository.UpdateAsync(leavetype);
        return Unit.Value;

    }
}
