using System.ComponentModel.DataAnnotations;

namespace Tap2Eat.RazorClient.Models.Auth;

public class ResendVerificationCodeRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo valido.")]
    public string Email { get; set; } = string.Empty;
}
