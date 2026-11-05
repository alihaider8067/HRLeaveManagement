using HR.LeaveManagement.Application.Features.LeaveAllocations.Queries.GetLeaveAllocationById;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Queries.GetLeaveAllocationList
{
    public class GetLeaveAllocationListRequest : IRequest<List<GetLeaveAllocationListDto>>
    {
        public string? UserId { get; set; }
    }
}
