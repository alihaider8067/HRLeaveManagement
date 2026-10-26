using HR.LeaveManagement.Application.Features.LeaveAllocations.LeaveAllocationDto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Requests.Commands
{
    public class UpdateLeaveAllocationCommand: IRequest<Unit>
    {

        public UpdateLeaveAllocationDto? LeaveAllocationDto { get;  set; }
    }
}
