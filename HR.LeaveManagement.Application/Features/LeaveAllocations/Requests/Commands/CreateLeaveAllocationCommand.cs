using HR.LeaveManagement.Application.Features.LeaveAllocations.LeaveAllocation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Requests.Commands
{
    public class CreateLeaveAllocationCommand : IRequest<int>
    {
        public int LeaveTypeId { get; set; }
        public int NumberOfDays { get; set; }
        public CreateLeaveAllocationDto? LeaveAllocationDto { get; set; }
    }
}
