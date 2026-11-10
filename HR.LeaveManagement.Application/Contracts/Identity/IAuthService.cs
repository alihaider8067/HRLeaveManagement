using HR.LeaveManagement.Application.Models;
using HR.LeaveManagement.Identity.Models;

namespace HR.LeaveManagement.Application.Contracts.Identity;

public interface IAuthService
{
    Task<AuthResponse> Login(AuthRequest request);
    Task<RegistrationResponse> Register(RegistrationRequest request);

}
