using HRLeaveManagementDomain.Common;
using System;
using System.Collections.Generic;
using System.Text;
namespace HRLeaveManagementDomain

{
    public class LeaveRequest : BaseDomainEntity
    {
       
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime DateRequested { get; set; }
        public string? RequestComments { get; set; }
        public int LeaveTypeId { get; set; }
        public LeaveType? LeaveType { get; set; }
        public DateTime? DateAction { get; set; }
        public bool? Approved { get; set; }
        public string? Cancelled { get; set; }
    }
}
