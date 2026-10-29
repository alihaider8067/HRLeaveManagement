using HR.LeaveManagement.Application.DTOs.Common;

namespace HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeById;

public class LeaveTypeIdDto : BaseDto
{
    public string? Name { get; set; }
    public int DefaultDays { get; set; }

}