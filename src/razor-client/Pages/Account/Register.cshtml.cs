using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tap2Eat.RazorClient.Models.Auth;
using Tap2Eat.RazorClient.Services;

namespace Tap2Eat.RazorClient.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly AuthApiClient _authApiClient;

    public RegisterModel(AuthApiClient authApiClient)
    {
        _authApiClient = authApiClient;
    }

    [BindProperty]
    public RegisterRequest Input { get; set; } = new();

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
            await _authApiClient.RegisterAsync(Input, cancellationToken);

            return RedirectToPage("/Account/VerifyEmail", new { email = Input.Email });
        }
        catch (AuthApiException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}
