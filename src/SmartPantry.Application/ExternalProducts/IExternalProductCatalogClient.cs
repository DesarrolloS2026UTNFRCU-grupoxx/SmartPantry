using System.Threading.Tasks;

namespace SmartPantryApp.ExternalProducts;

public interface IExternalProductCatalogClient
{
    Task<ExternalProductDto?> GetByBarcodeAsync(string barcode);
}