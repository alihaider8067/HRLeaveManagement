using HR.LeaveManagement.Application.DTOs.Common;

namespace HR.LeaveManagement.Application.Features.LeaveAllocations.LeaveAllocationDto
{
    public class UpdateLeaveAllocationDto : BaseDto
    {
        public int NumberOfDays { get; set; }
        public int LeaveTypeId { get; set; }
        public int period { get; set; }
    }
}