using System.Threading.Tasks;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shouldly;
using Xunit;

namespace SmartPantryApp.ExternalProducts;

public class ExternalProductAppService_Tests
{
    [Fact]
    public async Task Should_Return_Found_When_The_Product_Exists()
    {
        // Arrange
        var fakeClient = Substitute.For<IExternalProductCatalogClient>();
        fakeClient.GetByBarcodeAsync("3017620422003").Returns(new ExternalProductDto
        {
            Barcode = "3017620422003",
            Name = "Nutella",
            Brand = "Ferrero, Nutella",
            ImageUrl = "https://example.com/nutella.jpg"
        });
        var service = new ExternalProductAppService(fakeClient);

        // Act
        var result = await service.GetByBarcodeAsync(
            new ExternalProductLookupInputDto { Barcode = "3017620422003" });

        // Assert
        result.Status.ShouldBe(ExternalProductLookupStatus.Found);
        result.Product.ShouldNotBeNull();
        result.Product.Name.ShouldBe("Nutella");
    }

    [Fact]
    public async Task Should_Return_NotFound_When_The_Product_Does_Not_Exist()
    {
        // Arrange
        var fakeClient = Substitute.For<IExternalProductCatalogClient>();
        fakeClient.GetByBarcodeAsync("0000000000000").Returns((ExternalProductDto?)null);
        var service = new ExternalProductAppService(fakeClient);

        // Act
        var result = await service.GetByBarcodeAsync(
            new ExternalProductLookupInputDto { Barcode = "0000000000000" });

        // Assert
        result.Status.ShouldBe(ExternalProductLookupStatus.NotFound);
        result.Product.ShouldBeNull();
    }

    [Fact]
    public async Task Should_Keep_Missing_Fields_Null_When_The_Provider_Does_Not_Report_Them()
    {
        // Arrange
        var fakeClient = Substitute.For<IExternalProductCatalogClient>();
        fakeClient.GetByBarcodeAsync("3017620422003").Returns(new ExternalProductDto
        {
            Barcode = "3017620422003",
            Name = null,
            Brand = null,
            ImageUrl = null
        });
        var service = new ExternalProductAppService(fakeClient);

        // Act
        var result = await service.GetByBarcodeAsync(
            new ExternalProductLookupInputDto { Barcode = "3017620422003" });

        // Assert
        result.Status.ShouldBe(ExternalProductLookupStatus.Found);
        result.Product.ShouldNotBeNull();
        result.Product.Name.ShouldBeNull();
        result.Product.Brand.ShouldBeNull();
        result.Product.ImageUrl.ShouldBeNull();
    }

    [Fact]
    public async Task Should_Return_RateLimited_When_The_Provider_Limits_Requests()
    {
        // Arrange
        var fakeClient = Substitute.For<IExternalProductCatalogClient>();
        fakeClient.GetByBarcodeAsync("3017620422003")
            .ThrowsAsync(new ExternalProductRateLimitException());
        var service = new ExternalProductAppService(fakeClient);

        // Act
        var result = await service.GetByBarcodeAsync(
            new ExternalProductLookupInputDto { Barcode = "3017620422003" });

        // Assert
        result.Status.ShouldBe(ExternalProductLookupStatus.RateLimited);
        result.Product.ShouldBeNull();
    }

    [Fact]
    public async Task Should_Return_ServiceUnavailable_When_The_Provider_Is_Down()
    {
        // Arrange
        var fakeClient = Substitute.For<IExternalProductCatalogClient>();
        fakeClient.GetByBarcodeAsync("3017620422003")
            .ThrowsAsync(new ExternalProductServiceUnavailableException());
        var service = new ExternalProductAppService(fakeClient);

        // Act
        var result = await service.GetByBarcodeAsync(
            new ExternalProductLookupInputDto { Barcode = "3017620422003" });

        // Assert
        result.Status.ShouldBe(ExternalProductLookupStatus.ServiceUnavailable);
        result.Product.ShouldBeNull();
    }
}