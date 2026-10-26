using HR.LeaveManagement.Application.Features.LeaveAllocations.LeaveAllocation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Requests.Queries
{
    public class GetLeaveAllocationListRequest : IRequest<List<LeaveAllocationDto>>
    {
        public GetLeaveAllocationListRequest()
        {
        }
    }
}
