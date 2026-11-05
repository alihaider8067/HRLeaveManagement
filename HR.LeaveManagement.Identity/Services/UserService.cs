using HR.LeaveManagement.Identity.Contracts;
using HR.LeaveManagement.Identity.Models;
using Microsoft.AspNetCore.Identity;
using System.Linq;

namespace HR.LeaveManagement.Identity.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Employee?> GetEmployee(string userId)
        {
            var employee = await _userManager.FindByIdAsync(userId);

            if (employee is null)
            {
                return null;
            }

            return new Employee
            {
                Email = employee.Email,
                Id = employee.Id,
                Firstname = employee.FirstName,
                Lastname = employee.LastName
            };
        }

        public async Task<IReadOnlyList<Employee>> GetEmployees()
        {
            var employees = await _userManager.GetUsersInRoleAsync("Employee");
            return employees.Select(q => new Employee { 
                Id = q.Id,
                Email = q.Email,
                Firstname = q.FirstName,
                Lastname = q.LastName
            }).ToList();
        }
    }
}
