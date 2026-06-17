using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tap2Eat.RazorClient.Models.Auth;
using Tap2Eat.RazorClient.Services;

namespace Tap2Eat.RazorClient.Pages.Account;

public class ForgotPasswordModel : PageModel
{
    private readonly AuthApiClient _authApiClient;

    public ForgotPasswordModel(AuthApiClient authApiClient)
    {
        _authApiClient = authApiClient;
    }

    [BindProperty]
    public ForgotPasswordRequest Input { get; set; } = new();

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
            await _authApiClient.ForgotPasswordAsync(Input, cancellationToken);

            return RedirectToPage("/Account/ResetPassword", new { email = Input.Email });
        }
        catch (AuthApiException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}
