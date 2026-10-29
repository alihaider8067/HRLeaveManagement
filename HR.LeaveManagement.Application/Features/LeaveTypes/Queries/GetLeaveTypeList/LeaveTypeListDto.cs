using HR.LeaveManagement.Application.DTOs.Common;

namespace HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeList;

public class LeaveTypeListDto : BaseDto
{
    public string? Name { get; set; }
    public int DefaultDays { get; set; }

}