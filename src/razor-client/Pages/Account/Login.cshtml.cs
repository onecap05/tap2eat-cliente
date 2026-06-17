using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tap2Eat.RazorClient.Models.Auth;
using Tap2Eat.RazorClient.Services;

namespace Tap2Eat.RazorClient.Pages.Account;

public class LoginModel : PageModel
{
    private readonly AuthApiClient _authApiClient;

    public LoginModel(AuthApiClient authApiClient)
    {
        _authApiClient = authApiClient;
    }

    [BindProperty]
    public LoginRequest Input { get; set; } = new();

    public string? ErrorMessage { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var response = await _authApiClient.LoginAsync(Input, cancellationToken);
            SaveSession(response);

            return GetRedirectByRole(response.AccessToken);
        }
        catch (AuthApiException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }

    private void SaveSession(LoginResponse response)
    {
        HttpContext.Session.SetString(AuthSessionKeys.AccessToken, response.AccessToken);
        HttpContext.Session.SetString(AuthSessionKeys.RefreshToken, response.RefreshToken);
        HttpContext.Session.SetString(AuthSessionKeys.TokenType, string.IsNullOrWhiteSpace(response.TokenType) ? "Bearer" : response.TokenType);
    }

    private IActionResult GetRedirectByRole(string accessToken)
    {
        var role = ExtractRole(accessToken);

        return role switch
        {
            "RESTAURANT_OWNER" => RedirectToPage("/Owner/Dashboard"),
            "CUSTOMER" => RedirectToPage("/Customer/Restaurants"),
            _ => RejectUnknownRole()
        };
    }

    private IActionResult RejectUnknownRole()
    {
        HttpContext.Session.Clear();
        ErrorMessage = "No se pudo determinar el tipo de usuario.";

        return Page();
    }

    private static string? ExtractRole(string accessToken)
    {
        var payload = DecodeJwtPayload(accessToken);

        if (payload is null)
        {
            return null;
        }

        foreach (var propertyName in new[] { "role", "authorities", "roles" })
        {
            if (!payload.RootElement.TryGetProperty(propertyName, out var property))
            {
                continue;
            }

            var role = GetRoleFromJson(property);

            if (!string.IsNullOrWhiteSpace(role))
            {
                return NormalizeRole(role);
            }
        }

        return null;
    }

    private static JsonDocument? DecodeJwtPayload(string token)
    {
        try
        {
            var parts = token.Split('.');

            if (parts.Length < 2)
            {
                return null;
            }

            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

            return JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));
        }
        catch
        {
            return null;
        }
    }

    private static string? GetRoleFromJson(JsonElement property)
    {
        if (property.ValueKind == JsonValueKind.String)
        {
            return property.GetString();
        }

        if (property.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in property.EnumerateArray())
            {
                var role = GetRoleFromJson(item);

                if (!string.IsNullOrWhiteSpace(role))
                {
                    return role;
                }
            }
        }

        if (property.ValueKind == JsonValueKind.Object)
        {
            foreach (var propertyName in new[] { "authority", "role", "name" })
            {
                if (property.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String)
                {
                    return value.GetString();
                }
            }
        }

        return null;
    }

    private static string NormalizeRole(string role)
    {
        return role.Trim().ToUpperInvariant().Replace("ROLE_", string.Empty);
    }
}
