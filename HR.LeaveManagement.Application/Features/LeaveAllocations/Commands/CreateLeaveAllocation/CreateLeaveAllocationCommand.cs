using HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.UpdateLeaveAllocation;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.CreateLeaveAllocation
{
    public class CreateLeaveAllocationCommand : IRequest<int>
    {
        //public int LeaveTypeId { get; set; }
        //public int NumberOfDays { get; set; }
        public CreateLeaveAllocationDto? LeaveAllocationDto { get; set; }
        //public UpdateLeaveAllocationDto? LeaveAllocationDto { get; set; }
    }
}
