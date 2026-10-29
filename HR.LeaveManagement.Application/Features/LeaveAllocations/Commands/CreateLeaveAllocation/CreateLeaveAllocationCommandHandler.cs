
using AutoMapper;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.CreateLeaveAllocation.Validator;

using HR.LeaveManagement.Application.Contracts.Persistance;
using HRLeaveManagementDomain;
using MediatR;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Queries.GetLeaveAllocationById;

namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.CreateLeaveAllocation;

public class CreateLeaveAllocationCommandHandler
    : IRequestHandler<CreateLeaveAllocationCommand, int>
{
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly IMapper _mapper;
    private readonly ILeaveAllocationRepository _leaveAllocationRepository;

    public CreateLeaveAllocationCommandHandler(
        IMapper mapper,
           ILeaveTypeRepository leaveTypeRepository,
        ILeaveAllocationRepository leaveAllocationRepository)
    {
        _mapper = mapper;
        _leaveTypeRepository = leaveTypeRepository;
        _leaveAllocationRepository = leaveAllocationRepository;
    }

    public async Task<int> Handle(
        CreateLeaveAllocationCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new CreateLeaveAllocationDtoValidator(_leaveTypeRepository);
        var validationResult = await validator.ValidateAsync(
        request.LeaveAllocationDto,
         cancellationToken);

        if (validator.IsValid == false)
        {
            throw new Exception();
        }
        var leaveAllocation =
            _mapper.Map<LeaveAllocation>(request.LeaveAllocationDto);

        var newLeaveAllocation =
            await _leaveAllocationRepository.AddAsync(leaveAllocation);

        return newLeaveAllocation.Id;
    }

    private static CreateLeaveAllocationDto? GetLeaveAllocationDto(CreateLeaveAllocationCommand request)
    {
        return request.LeaveAllocationDto;
    }
}
