using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace SmartPantryApp.ExternalProducts;

public interface IExternalProductAppService : IApplicationService
{
    Task<ExternalProductLookupResultDto> GetByBarcodeAsync(ExternalProductLookupInputDto input);
}

// recibe un dto con el barcode y devuelve un dto con la informacion del producto si no encuntra devuelve Status = NotFound y Product = null