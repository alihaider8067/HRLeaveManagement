using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Queries.GetLeaveAllocationById
{
    public class GetLeaveAllocationIdQueries : IRequest<LeaveAllocationIdDto>
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
    }
}