namespace HR.LeaveManagement.Identity.Models;

public sealed class AuthRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

public sealed class RegistrationRequest
{
    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;
}

public sealed class AuthResponse
{
    public string Id { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Token { get; set; } = string.Empty;
}

public sealed class RegistrationResponse
{
    public string UserId { get; set; } = string.Empty;
}

public sealed class Employee
{
    public string Id { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Firstname { get; set; }

    public string? Lastname { get; set; }
}
