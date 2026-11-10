using AutoMapper;
using FluentValidation;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Persistance;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.CreateLeaveAllocation.Validator;
using HRLeaveManagementDomain;
using MediatR;

namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.CreateLeaveAllocation;

public class CreateLeaveAllocationCommandHandler
    : IRequestHandler<CreateLeaveAllocationCommand, int>
{
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly ILeaveAllocationRepository _leaveAllocationRepository;
    private readonly IMapper _mapper;
    private readonly IUserService _userService;

    public CreateLeaveAllocationCommandHandler(
        IMapper mapper,
        ILeaveTypeRepository leaveTypeRepository,
        ILeaveAllocationRepository leaveAllocationRepository,
        IUserService userService)
    {
        _mapper = mapper;
        _leaveTypeRepository = leaveTypeRepository;
        _leaveAllocationRepository = leaveAllocationRepository;
        _userService = userService;
    }

    public async Task<int> Handle(
        CreateLeaveAllocationCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.LeaveAllocationDto;

        var leaveTypes = await _leaveTypeRepository.GetAllAsync();
      
        var leaveType = leaveTypes.FirstOrDefault(x => x.Id == dto.LeaveTypeId);

        if (leaveType is null)
            throw new ValidationException("Leave type not found.");

     
        dto.NumberOfDays = leaveType.DefaultDays;

        var validator = new CreateLeaveAllocationDtoValidator(_leaveTypeRepository);
        var validationResult = await validator.ValidateAsync(dto, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

    
        var employees = await _userService.GetEmployees();
     

        if (employees.Count == 0)
            throw new ValidationException("No employees found. Register an employee user first.");

        var period = DateTime.Now.Year;

      
        var existing = (await _leaveAllocationRepository.GetAllAsync())
            .Where(a => a.LeaveTypeId == leaveType.Id && a.period == period)
            .Select(a => a.EmployeeId)
            .ToHashSet();

        var created = 0;

        foreach (var employee in employees)
        {
           
            if (existing.Contains(employee.Id))
                continue;

            var allocation = new LeaveAllocation
            {
                EmployeeId = employee.Id,
                LeaveTypeId = leaveType.Id,
                NumberOfDays = leaveType.DefaultDays,
                period = period
            };

            await _leaveAllocationRepository.AddAsync(allocation);
            created++;
        }

        return created;

       

        return created;
    }
}