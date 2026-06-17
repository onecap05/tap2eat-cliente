using System.ComponentModel.DataAnnotations;

namespace Tap2Eat.RazorClient.Models.Auth;

public class RegisterRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo valido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contrasena es obligatoria.")]
    [MinLength(8, ErrorMessage = "La contrasena debe tener al menos 8 caracteres.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecciona un tipo de cuenta.")]
    [RegularExpression("CUSTOMER|RESTAURANT_OWNER", ErrorMessage = "Selecciona un tipo de cuenta valido.")]
    public string Role { get; set; } = "CUSTOMER";

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    public string LastName { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Ingresa un telefono valido.")]
    public string? Phone { get; set; }
}
