using AutoMapper;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.UpdateLeaveRequest.Validator;
using HR.LeaveManagement.Application.Contracts.Persistance;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveRequests.Commands.UpdateLeaveRequest;

public class UpdateLeaveRequestsCommandHandler : IRequestHandler<UpdateLeaveRequestsCommand, Unit>
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly IMapper _mapper;
    public UpdateLeaveRequestsCommandHandler(
        ILeaveRequestRepository leaveRequestRepository,
        ILeaveTypeRepository leaveTypeRepository,
        IMapper mapper)
    {
        _leaveRequestRepository = leaveRequestRepository;
        _leaveTypeRepository = leaveTypeRepository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateLeaveRequestsCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateLeaveRequestDtoValidator(_leaveTypeRepository);
        var validatorresult = await validator.ValidateAsync(request.LeaveRequestDto);
        if (validatorresult.IsValid == false)
        {
            throw new ValidationException(validatorresult);
        }
        var leaveRequest = await _leaveRequestRepository.GetAsyncById(request.Id);
        if (request.LeaveRequestDto == null)
        {

            _mapper.Map(request.LeaveRequestDto, leaveRequest);
            await _leaveRequestRepository.UpdateAsync(leaveRequest);
        }
        else if (request.ChangeLeaveRequestApprovalDto != null)
        {

            await _leaveRequestRepository.ChangeApprovalStatus(leaveRequest, request.ChangeLeaveRequestApprovalDto);
        }

        return Unit.Value;
    }

    
}
