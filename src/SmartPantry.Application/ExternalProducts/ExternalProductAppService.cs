using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace SmartPantryApp.ExternalProducts;

public class ExternalProductAppService : ApplicationService, IExternalProductAppService
{
    private readonly IExternalProductCatalogClient _catalogClient;

    public ExternalProductAppService(IExternalProductCatalogClient catalogClient)
    {
        _catalogClient = catalogClient;
    }

    public async Task<ExternalProductLookupResultDto> GetByBarcodeAsync(ExternalProductLookupInputDto input)
    {
        try
        {
            var product = await _catalogClient.GetByBarcodeAsync(input.Barcode);

            if (product == null)
            {
                return new ExternalProductLookupResultDto
                {
                    Status = ExternalProductLookupStatus.NotFound,
                    Product = null
                };
            }

            return new ExternalProductLookupResultDto
            {
                Status = ExternalProductLookupStatus.Found,
                Product = product
            };
        }
        catch (ExternalProductRateLimitException)
        {
            return new ExternalProductLookupResultDto
            {
                Status = ExternalProductLookupStatus.RateLimited,
                Product = null
            };
        }
        catch (ExternalProductServiceUnavailableException)
        {
            return new ExternalProductLookupResultDto
            {
                Status = ExternalProductLookupStatus.ServiceUnavailable,
                Product = null
            };
        }
    }

    //Le pide el producto al cliente y convierte lo que pase (producto, null o una de las dos excepciones) en un sobre con su estado.
}