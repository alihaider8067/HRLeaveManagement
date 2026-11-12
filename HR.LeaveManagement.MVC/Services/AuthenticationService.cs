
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

    public AuthenticationService(
        Client client,
        ILocalStorageService localStorage,
        IHttpContextAccessor httpContextAccessor)
        : base(client, localStorage)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<bool> Authenticate(string email, string password)
    {
        Console.WriteLine($" Calling API. BaseAddress = {_client.HttpClient.BaseAddress}");

        HttpResponseMessage result;

        try
        {
            result = await _client.HttpClient.PostAsJsonAsync(
                "api/Account/login",
                new { email, password });
        }
        catch (Exception ex)
        {
            Console.WriteLine($" API call threw: {ex}");
            return false;
        }

        var raw = await result.Content.ReadAsStringAsync();

        Console.WriteLine($" API status: {(int)result.StatusCode}");
        Console.WriteLine($" API body: {raw}");

        if (!result.IsSuccessStatusCode)
            return false;

        var authResponse = JsonSerializer.Deserialize<AuthResponse>(
            raw,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (string.IsNullOrWhiteSpace(authResponse?.Token))
        {
            Console.WriteLine("Token is empty after deserializing");
            return false;
        }

        try
        {
            var claims = ReadClaims(authResponse.Token).ToList();

            // Store JWT as a claim for API requests
            claims.Add(new Claim("AccessToken", authResponse.Token));

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var user = new ClaimsPrincipal(identity);

            // Create MVC authentication cookie
            await _httpContextAccessor.HttpContext!.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                user,
                new AuthenticationProperties
                {
                    IsPersistent = false,
                    AllowRefresh = true
                });

            Console.WriteLine(" Cookie sign-in OK");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Claims/SignIn threw: {ex}");
            return false;
        }

        try
        {
            // Store JWT in ASP.NET Core Session
            _localStorage.SetStorageValue("token", authResponse.Token);

            Console.WriteLine(" Session token storage OK");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Session storage error: {ex}");
        }

        return true;
    }

    public async Task<bool> Register(RegisterVM registration)
    {
        var response = await _client.HttpClient.PostAsJsonAsync(
            "api/Auth/register",
            registration);

        if (!response.IsSuccessStatusCode)
            return false;

        return await Authenticate(
            registration.Email,
            registration.Password);
    }

    public async Task Logout()
    {
        // Remove JWT from ASP.NET Core Session
        _localStorage.ClearStorage(new List<string> { "token" });

        // Remove MVC authentication cookie
        await _httpContextAccessor.HttpContext!.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);
    }

    private static IEnumerable<Claim> ReadClaims(string token)
    {
        var parts = token.Split('.');

        if (parts.Length != 3)
            throw new ArgumentException("Invalid JWT token.");

        var payload = parts[1]
            .Replace('-', '+')
            .Replace('_', '/');

        payload = payload.PadRight(
            payload.Length + (4 - payload.Length % 4) % 4,
            '=');

        using var document = JsonDocument.Parse(
            Convert.FromBase64String(payload));

        var claims = document.RootElement
            .EnumerateObject()
            .Where(property =>
                property.Value.ValueKind == JsonValueKind.String)
            .Select(property =>
                new Claim(property.Name, property.Value.GetString()!))
            .ToList();

        var name = claims.FirstOrDefault(c =>
            c.Type is "unique_name" or "name" or "email")?.Value;

        if (name is not null)
        {
            claims.Add(new Claim(ClaimTypes.Name, name));
        }

        foreach (var role in claims
            .Where(c => c.Type is "role" or "roles")
            .ToList())
        {
            claims.Add(new Claim(ClaimTypes.Role, role.Value));
        }

        return claims;
    }

    private sealed class AuthResponse
    {
        public string? Token { get; set; } 
    }
}
