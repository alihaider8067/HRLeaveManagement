using AutoMapper;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Queries;
using HRLeaveManagementDomain;
namespace HR.LeaveManagement.Application.Contracts.Persistance;

public interface ILeaveAllocationRepository : IGenericRepository<LeaveAllocation>
{
    Task<LeaveAllocation> GetLeaveAllocationWithDetails(int id);
    Task<LeaveAllocation?> GetLeaveAllocationWithDetails(int id, string userId);
    Task<List<LeaveAllocation>> GetLeaveAllocationsWithDetails();
    Task<List<LeaveAllocation>> GetLeaveAllocationsWithDetails(string userId);

}
