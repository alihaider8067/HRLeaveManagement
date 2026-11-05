using MediatR;

namespace HR.LeaveManagement.Application.Features.LeaveRequests.Queries.GetLeaveRequestList;

public class GetLeaveRequestListRequest : IRequest<List<LeaveRequestListDto>>
{
    public string? UserId { get; set; }
}
