using HR.LeaveManagement.Application.DTOs.Common;

namespace HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType;

public class CreateLeaveTypeDto:BaseDto
{
    public string? Name { get; set; }
    public int DefaultDays { get; set; }
}
