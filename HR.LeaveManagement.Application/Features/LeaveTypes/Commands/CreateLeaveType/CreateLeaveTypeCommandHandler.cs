
using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistance;
using HRLeaveManagementDomain;
using MediatR;
using System.ComponentModel.DataAnnotations;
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
        var validator = new CreateLeaveTypeDtoValidator();
        var validationResult = await validator.ValidateAsync(request.LeaveTypeDto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException();
        }

        var leaveType = _mapper.Map<LeaveType>(request.LeaveTypeDto);

        var newLeaveType = await _leaveTypeRepository.AddAsync(leaveType);

        return newLeaveType.Id;
    }
}
