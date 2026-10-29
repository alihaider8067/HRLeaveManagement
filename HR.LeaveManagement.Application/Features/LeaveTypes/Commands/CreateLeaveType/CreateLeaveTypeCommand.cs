
using MediatR;

namespace HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType;

public class CreateLeaveTypeCommand : IRequest<int>
{
    public CreateLeaveTypeDto? LeaveTypeDto { get; set; }
}
