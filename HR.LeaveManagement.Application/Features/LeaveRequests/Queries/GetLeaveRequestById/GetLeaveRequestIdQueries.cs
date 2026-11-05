using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveRequests.Queries.GetLeaveRequestById;

public  class GetLeaveRequestIdQueries: IRequest<LeaveRequestDto>
{
    public int Id
    {
        get; set;
    }

    public string? UserId { get; set; }
}
