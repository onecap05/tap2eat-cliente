using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tap2Eat.RazorClient.Models.Auth;
using Tap2Eat.RazorClient.Services;

namespace Tap2Eat.RazorClient.Pages.Account;

public class VerifyEmailModel : PageModel
{
    private readonly AuthApiClient _authApiClient;

    public VerifyEmailModel(AuthApiClient authApiClient)
    {
        _authApiClient = authApiClient;
    }

    [BindProperty]
    public VerifyEmailRequest Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Email { get; set; }

    public string? ErrorMessage { get; private set; }
    public string? SuccessMessage { get; private set; }
    public string? ResendMessage { get; private set; }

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
            var response = await _authApiClient.VerifyEmailAsync(Input, cancellationToken);
            SuccessMessage = response.Message;

            return RedirectToPage("/Account/Login");
        }
        catch (AuthApiException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }

    public async Task<IActionResult> OnPostResendAsync(CancellationToken cancellationToken)
    {
        ModelState.Clear();

        if (string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "No se encontro el correo para reenviar el codigo.";
            return Page();
        }

        try
        {
            var response = await _authApiClient.ResendVerificationCodeAsync(
                new ResendVerificationCodeRequest { Email = Email },
                cancellationToken);
            ResendMessage = response.Message;

            return Page();
        }
        catch (AuthApiException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}
