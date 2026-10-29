using HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeList;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveTypes.Commands.UpdateLeaveType;

public class UpdateLeaveTypeCommand: IRequest<Unit>
{
    public UpdateLeaveTypeDto? LeaveTypeDto { get; set; }
}
