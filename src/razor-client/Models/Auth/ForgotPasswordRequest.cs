using System.ComponentModel.DataAnnotations;

namespace Tap2Eat.RazorClient.Models.Auth;

public class ForgotPasswordRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo valido.")]
    public string Email { get; set; } = string.Empty;
}
