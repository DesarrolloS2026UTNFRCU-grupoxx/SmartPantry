using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using SmartPantryApp.ExternalProducts;

namespace SmartPantry.ExternalProducts;

public class OpenFoodFactsProductCatalogClient : IExternalProductCatalogClient
{
    private const string Fields = "code,product_name,product_name_es,brands,image_front_url";

    private readonly HttpClient _httpClient;

    public OpenFoodFactsProductCatalogClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ExternalProductDto?> GetByBarcodeAsync(string barcode)
    {
        var path = $"product/{Uri.EscapeDataString(barcode)}?fields={Uri.EscapeDataString(Fields)}";

        try
        {
            using var response = await _httpClient.GetAsync(path);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            // Si el número que contestó es 429 (demasiadas consultas), salta con el cartel del límite
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                throw new ExternalProductRateLimitException();
            }
            //Si la respuesta no fue exitosa (cualquier otro error, como 500 o 503), sale con el cartel de proveedor caído
            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalProductServiceUnavailableException();
            }

            var body = await response.Content.ReadFromJsonAsync<OpenFoodFactsResponse>();
            var product = body?.Product;

            if (product is null)
            {
                throw new ExternalProductServiceUnavailableException();
            }
            //arma el producto a devolver
            return new ExternalProductDto
            {
                Barcode = barcode,
                Name = Clean(product.ProductNameEs) ?? Clean(product.ProductName),
                Brand = Clean(product.Brands),
                ImageUrl = Clean(product.ImageFrontUrl)
            };
        }
        catch (TaskCanceledException ex)
        {
            throw new ExternalProductServiceUnavailableException(ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ExternalProductServiceUnavailableException(ex);
        }
        catch (JsonException ex)
        {
            throw new ExternalProductServiceUnavailableException(ex);
        }
    }
    //si el texto está vacío o en blanco, devuelve null, Si tiene contenido lo devuelve igual
    private static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}

// es lo que sale a internet a consultar Open Food Facts y devuelve un producto con los datos
// que le interesan a la app. Si no lo encuentra devuelve null. Si hay demasiadas consultas (429),
// lanza una excepcion especifica para el limite. Si hay un error de conexion, timeout, respuesta
// ilegible o falla del servicio, lanza la excepción de proveedor no disponible.