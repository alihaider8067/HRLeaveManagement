
using HR.LeaveManagement.Application.DTOs.Common;
using HR.LeaveManagement.Application.Features.LeaveTypes.LeaveType;

namespace HR.LeaveManagement.Application.Features.LeaveAllocations.LeaveAllocation
{
    public class LeaveAllocationDto : BaseDto
    {
        public int NumberOfDays { get; set; }

        public int LeaveTypeId { get; set; }

        public LeaveTypeDto? LeaveType { get; set; }

        public int period { get; set; }
    }
}
