using System.ComponentModel.DataAnnotations;

namespace SmartPantryApp.ExternalProducts;

public class ExternalProductLookupInputDto
{
    [Required(ErrorMessage = "El código de barras es obligatorio.")]
    [RegularExpression(@"^\d{8,14}$", ErrorMessage = "El código de barras debe tener entre 8 y 14 dígitos.")]
    public string Barcode { get; set; } = string.Empty;
}

//esto mira lo ingresado por el ususario y valida que sea un codigo de barras valido, si no lo es, tira un error