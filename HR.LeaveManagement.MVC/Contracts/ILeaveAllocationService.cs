using HR.LeaveManagement.MVC.Models.LeaveAllocationsVM;
using HR.LeaveManagement.MVC.Services.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HR.LeaveManagement.MVC.Contracts
{
    public interface ILeaveAllocationService
    {
        Task<Response<int>> CreateLeaveAllocations(int leaveTypeId);
        Task<List<LeaveAllocationVM>> GetLeaveAllocations(bool isLoggedInUser);
        Task<Response<int>> UpdateLeaveAllocation(UpdateLeaveAllocationVM model);
        Task<Response<int>> DeleteLeaveAllocation(int id);
    }
}
