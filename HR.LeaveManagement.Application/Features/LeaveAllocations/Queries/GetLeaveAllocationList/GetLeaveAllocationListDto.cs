using HR.LeaveManagement.Application.DTOs.Common;
using HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeList;
namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Queries.GetLeaveAllocationList
{
    public class GetLeaveAllocationListDto : BaseDto
  
    {
        public int NumberOfDays { get; set; }

        public int LeaveTypeId { get; set; }

        public LeaveTypeListDto? LeaveType { get; set; }

        public int Period { get; set; }
    }
}



