using HR.LeaveManagement.Identity.Models;

namespace HR.LeaveManagement.Identity.Contracts;

public interface IUserService
{
    Task<Employee?> GetEmployee(string userId);

    Task<IReadOnlyList<Employee>> GetEmployees();
}
