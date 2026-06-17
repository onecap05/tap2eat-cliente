using System.ComponentModel.DataAnnotations;

namespace Tap2Eat.RazorClient.Models.Auth;

public class VerifyEmailRequest
{
    [Required(ErrorMessage = "El codigo es obligatorio.")]
    public string Code { get; set; } = string.Empty;
}
