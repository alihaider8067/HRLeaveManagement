using HRLeaveManagementDomain.Common;

namespace HRLeaveManagementDomain
{


    public class LeaveAllocation : BaseDomainEntity
    {

        public int NumberOfDays { get; set; }
        public int LeaveTypeId { get; set; }
        public LeaveType? LeaveType { get; set; }
        public int period { get; set; }
        public string? EmployeeId { get; set; }
    }
}
