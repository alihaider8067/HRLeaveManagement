using System;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.UpdateLeaveRequest;
using HRLeaveManagementDomain;
namespace HR.LeaveManagement.Application.Contracts.Persistance;

public interface ILeaveRequestRepository:IGenericRepository<LeaveRequest>
{
    Task<LeaveRequest> GetLeaveRequestWithDetails(int id);
    Task<LeaveRequest?> GetLeaveRequestWithDetails(int id, string userId);
    Task<List<LeaveRequest>> GetLeaveRequestsWithDetails(string userId);
  
    Task ChangeApprovalStatus(LeaveRequest leaveRequest, ChangeLeaveRequestApprovalDto changeLeaveRequestApprovalDto);
    Task<List<LeaveRequest>> GetLeaveRequestsWithDetails();
}
