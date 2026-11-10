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
        Console.WriteLine($"[1] Calling API. BaseAddress = {_client.HttpClient.BaseAddress}");

        HttpResponseMessage result;
        try
        {
            result = await _client.HttpClient.PostAsJsonAsync("api/Account/login", new { email, password });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[X] API call threw: {ex}");
            return false;
        }

        var raw = await result.Content.ReadAsStringAsync();
        Console.WriteLine($"[2] API status: {(int)result.StatusCode}");
        Console.WriteLine($"[3] API body: {raw}");

        if (!result.IsSuccessStatusCode)
            return false;

        var authResponse = System.Text.Json.JsonSerializer.Deserialize<AuthResponse>(
            raw, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (string.IsNullOrWhiteSpace(authResponse?.Token))
        {
            Console.WriteLine("[X] Token is empty after deserializing");
            return false;
        }

        try
        {
            var claims = ReadClaims(authResponse.Token).ToList();
            claims.Add(new Claim("AccessToken", authResponse.Token));
            Console.WriteLine("[4] Claims read OK");

            var user = new ClaimsPrincipal(
                new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

            await _httpContextAccessor.HttpContext!.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, user);
            Console.WriteLine("[5] Cookie sign-in OK");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[X] Claims/SignIn threw: {ex}");
            return false;
        }

        try
        {
            _localStorage.SetStorageValue("token", authResponse.Token);
            Console.WriteLine("[6] Local storage OK");
        }
        catch (Exception ex)
        {
            // don't fail the login because of this
            Console.WriteLine($"[!] Local storage threw (ignored): {ex}");
        }

        return true;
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
