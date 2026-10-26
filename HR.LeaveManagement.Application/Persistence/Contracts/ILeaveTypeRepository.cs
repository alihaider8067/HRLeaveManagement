using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HRLeaveManagementDomain;
namespace HR.LeaveManagement.Application.Persistence.Contracts
{
    public interface ILeaveTypeRepository : IGenericRepository<LeaveType>
    {
        Task Update(object leavetype);
    }
}
