using AutoMapper;
using HR.LeaveManagement.Application.Features.LeaveAllocations.LeaveAllocation;
using HRLeaveManagementDomain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
namespace HR.LeaveManagement.Application.Persistence.Contracts
{
    public interface ILeaveAllocationRepository : IGenericRepository<LeaveAllocation>
    {
        Task<LeaveAllocation> GetLeaveAllocationWithDetails(int id);
        Task<List<LeaveAllocation>> GetLeaveAllocationsWithDetails();
        Task<List<LeaveAllocation>> GetLeaveAllocationsWithDetails(string userId);
    
    }
}
