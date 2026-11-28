namespace SmartPantryApp.ExternalProducts;

public class ExternalProductLookupResultDto
{
    public ExternalProductLookupStatus Status { get; set; }
    public ExternalProductDto? Product { get; set; }
}

//lo que devuelve la búsqueda de productos externos, incluyendo el estado y el producto encontrado (si aplica)