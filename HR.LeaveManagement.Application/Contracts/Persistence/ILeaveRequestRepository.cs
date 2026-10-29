using System;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.UpdateLeaveRequest;
using HRLeaveManagementDomain;
namespace HR.LeaveManagement.Application.Contracts.Persistance;

public interface ILeaveRequestRepository:IGenericRepository<LeaveRequest>
{
    Task<LeaveRequest> GetLeaveRequestWithDetails(int id);
    Task<List<LeaveRequest>> GetLeaveRequestsWithDetails();
  
    Task ChangeApprovalStatus(LeaveRequest leaveRequest, ChangeLeaveRequestApprovalDto changeLeaveRequestApprovalDto);

}
