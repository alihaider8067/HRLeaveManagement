using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistance;
using HR.LeaveManagement.Application.Exceptions;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType.Validator;
using HRLeaveManagementDomain;
using MediatR;

namespace HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType;

public class CreateLeaveTypeCommandHandler
    : IRequestHandler<CreateLeaveTypeCommand, int>
{
    private readonly IMapper _mapper;
    private readonly ILeaveTypeRepository _leaveTypeRepository;

    public CreateLeaveTypeCommandHandler(
        IMapper mapper,
        ILeaveTypeRepository leaveTypeRepository)
    {
        _mapper = mapper;
        _leaveTypeRepository = leaveTypeRepository;
    }

    public async Task<int> Handle(
        CreateLeaveTypeCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Validate request
        if (request.LeaveTypeDto is null)
        {
            throw new ValidationException(
                "Leave Type information is required.");
        }

        // 2. FluentValidation
        var validator = new CreateLeaveTypeDtoValidator();

        var validationResult = await validator.ValidateAsync(
            request.LeaveTypeDto,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult);
        }

        // 3. Map DTO to Entity
        var leaveType = _mapper.Map<LeaveType>(
            request.LeaveTypeDto);

        // 4. Save in database
        var newLeaveType = await _leaveTypeRepository.AddAsync(
            leaveType);

        // 5. Return generated ID
        return newLeaveType.Id;
    }
}