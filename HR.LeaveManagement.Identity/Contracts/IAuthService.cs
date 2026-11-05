using HR.LeaveManagement.Identity.Models;

namespace HR.LeaveManagement.Identity.Contracts;

public interface IAuthService
{
    Task<AuthResponse> Login(AuthRequest request);

    Task<RegistrationResponse> Register(RegistrationRequest request);
}