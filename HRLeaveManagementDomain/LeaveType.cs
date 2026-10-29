using HRLeaveManagementDomain.Common;
namespace HRLeaveManagementDomain
{
    public class LeaveType : BaseDomainEntity
    {

        public string? Name { get; set; }
        public int DefaultDays { get; set; }



    }
}
