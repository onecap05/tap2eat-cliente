using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tap2Eat.RazorClient.Models.Auth;
using Tap2Eat.RazorClient.Services;

namespace Tap2Eat.RazorClient.Pages.Account;

public class ResetPasswordModel : PageModel
{
    private readonly AuthApiClient _authApiClient;

    public ResetPasswordModel(AuthApiClient authApiClient)
    {
        _authApiClient = authApiClient;
    }

    [BindProperty]
    public ResetPasswordRequest Input { get; set; } = new();

    public string? ErrorMessage { get; private set; }

    public void OnGet(string? email)
    {
        Input.Email = email ?? string.Empty;
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _authApiClient.ResetPasswordAsync(Input, cancellationToken);

            return RedirectToPage("/Account/Login");
        }
        catch (AuthApiException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}
