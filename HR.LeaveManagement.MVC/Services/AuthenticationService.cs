using HR.LeaveManagement.MVC.Models;
using HR.LeaveManagement.MVC.Services.Base;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Text.Json;
using System.Security.Claims;

namespace HR.LeaveManagement.MVC.Contracts;

public class AuthenticationService : BaseHttpService, IAuthenticationService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthenticationService(Client client, ILocalStorageService localStorage, IHttpContextAccessor httpContextAccessor)
        : base(client, localStorage)
    {
        this._httpContextAccessor = httpContextAccessor;
    }

    public async Task<bool> Authenticate(string email, string password)
    {
        try
        {
            var result = await _client.HttpClient.PostAsJsonAsync("api/Auth/login", new { email, password });
            if (!result.IsSuccessStatusCode)
                return false;

            var authenticationResponse = await result.Content.ReadFromJsonAsync<AuthResponse>();

            if (!string.IsNullOrWhiteSpace(authenticationResponse?.Token))
            {
                var claims = ReadClaims(authenticationResponse.Token).ToList();

                // JWT ko cookie claims mein save karo
                claims.Add(new Claim("AccessToken", authenticationResponse.Token));

                var user = new ClaimsPrincipal(
                    new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults.AuthenticationScheme));

                await _httpContextAccessor.HttpContext!.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    user);

                _localStorage.SetStorageValue("token", authenticationResponse.Token);

                return true;
            }
            return false;
        }
        catch 
        {
            return false;
        }
    }

    public async Task<bool> Register(RegisterVM registration)
    {

        var response = await _client.HttpClient.PostAsJsonAsync("api/Auth/register", registration);

        if (response.IsSuccessStatusCode)
        {
            await Authenticate(registration.Email, registration.Password);
            return true;
        }
        return false;
    }

    public async Task Logout()
    {
        _localStorage.ClearStorage(new List<string> { "token" });
        await _httpContextAccessor.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    private static IEnumerable<Claim> ReadClaims(string token)
    {
        var payload = token.Split('.')[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
        using var document = JsonDocument.Parse(Convert.FromBase64String(payload));
        var claims = document.RootElement.EnumerateObject()
            .Where(property => property.Value.ValueKind == JsonValueKind.String)
            .Select(property => new Claim(property.Name, property.Value.GetString()!))
            .ToList();
        var name = claims.FirstOrDefault(c => c.Type is "unique_name" or "name" or "email")?.Value;
        if (name is not null)
            claims.Add(new Claim(ClaimTypes.Name, name));
        foreach (var role in claims.Where(c => c.Type is "role" or "roles").ToList())
            claims.Add(new Claim(ClaimTypes.Role, role.Value));
        return claims;
    }

    private sealed class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
    }
}
