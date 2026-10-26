using HR.LeaveManagement.Application.DTOs.Common;
using HR.LeaveManagement.Application.Features.LeaveTypes.LeaveType;
using System;
using System.Collections.Generic;
using System.Text;
namespace HR.LeaveManagement.Application.Features.LeaveRequests.LeaveRequest
{
    public class LeaveRequestDto:BaseDto
    {
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; }
        public DateTime DateRequested { get; set; }
        public string? RequestComments { get; set; }
        public int LeaveTypeId { get; set; }
        public LeaveTypeDto? LeaveType { get; set; }
        public DateTime? DateAction { get; set; }
        public bool? Approved { get; set; }
        public string? Cancelled { get; set; }
    }
}
