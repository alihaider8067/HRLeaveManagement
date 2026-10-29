using HR.LeaveManagement.Application.DTOs.Common;

namespace HR.LeaveManagement.Application.Features.LeaveTypes.Commands.UpdateLeaveType;

public class UpdateLeaveTypeDto : BaseDto
{
    public string? Name { get; set; }
    public int DefaultDays { get; set; }

}