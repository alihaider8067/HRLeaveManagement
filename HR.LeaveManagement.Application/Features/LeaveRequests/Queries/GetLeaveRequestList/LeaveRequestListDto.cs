using HR.LeaveManagement.Application.DTOs.Common;
using HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeList;
namespace HR.LeaveManagement.Application.Features.LeaveRequests.Queries.GetLeaveRequestList;

public class LeaveRequestListDto:BaseDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime DateRequested { get; set; }
    public string? RequestComments { get; set; }
    public int LeaveTypeId { get; set; }
    public LeaveTypeListDto? LeaveType { get; set; }
    public DateTime? DateAction { get; set; }
    public bool? Approved { get; set; }
    public string? Cancelled { get; set; }

}
