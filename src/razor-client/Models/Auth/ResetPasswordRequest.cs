using System.ComponentModel.DataAnnotations;

namespace Tap2Eat.RazorClient.Models.Auth;

public class ResetPasswordRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo valido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "El codigo es obligatorio.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "La nueva contrasena es obligatoria.")]
    [MinLength(8, ErrorMessage = "La contrasena debe tener al menos 8 caracteres.")]
    public string NewPassword { get; set; } = string.Empty;
}
