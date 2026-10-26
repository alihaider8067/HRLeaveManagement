using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using HRLeaveManagementDomain;
using HR.LeaveManagement.Application.Features.LeaveRequests.LeaveRequestDto;
namespace HR.LeaveManagement.Application.Features.LeaveRequests.Requests.Commands
{
    public class UpdateLeaveRequestsCommand : IRequest<int>
    {
       public int Id { get; set; }
        public UpdateLeaveRequestDto? LeaveRequestDto { get; set; }
        public ChangeLeaveRequestApprovalDto? ChangeLeaveRequestApprovalDto { get; set; }
    }
}
