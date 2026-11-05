using AutoMapper;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.UpdateLeaveRequest.Validator;
using HR.LeaveManagement.Application.Contracts.Persistance;
using HRLeaveManagementDomain;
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

    public async Task<Unit> Handle(
    UpdateLeaveRequestsCommand request,
    CancellationToken cancellationToken)
    {
        if (request.ChangeLeaveRequestApprovalDto is not null)
        {
            var leaveRequest = await _leaveRequestRepository
                .GetAsyncById(request.Id);

            if (leaveRequest is null)
                throw new NotFoundException(nameof(LeaveRequest), request.Id);

            await _leaveRequestRepository.ChangeApprovalStatus(
                leaveRequest,
                request.ChangeLeaveRequestApprovalDto);

            return Unit.Value;
        }

        if (request.LeaveRequestDto is null)
            throw new BadRequestException("A leave request update is required.");

        var validator = new UpdateLeaveRequestDtoValidator(
            _leaveTypeRepository);

        var validatorResult = await validator.ValidateAsync(
            request.LeaveRequestDto);

        if (!validatorResult.IsValid)
            throw new ValidationException(validatorResult);

        var existingLeaveRequest = await _leaveRequestRepository
            .GetAsyncById(request.Id);

        if (existingLeaveRequest is null)
            throw new NotFoundException(nameof(LeaveRequest), request.Id);

        _mapper.Map(request.LeaveRequestDto, existingLeaveRequest);

        await _leaveRequestRepository.UpdateAsync(existingLeaveRequest);

        return Unit.Value;
    }


}
