using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Domain.Categories;
using Mawthooq.Domain.Categories.ValueObjects;
using Mawthooq.Domain.LocalAgents.ValueObjects;
using Mawthooq.Domain.Manufacturers.ValueObjects;
using Mawthooq.Domain.Products;
using Mawthooq.Domain.Products.ValueObjects;
using Moq;
using Xunit;

namespace Mawthooq.Api.Controller.Tests.Commands.CreateProductEndpoint
{
    public class CreateProductEndpointTests : IClassFixture<ApiFactory>
    {
        private static readonly Guid ExistingCategoryId = Guid.NewGuid();
        private static readonly byte[] RowVersion = { 0, 0, 0, 0, 0, 0, 8, 33 };

        private readonly ApiFactory _factory;
        private readonly HttpClient _client;

        public CreateProductEndpointTests(ApiFactory factory)
        {
            _factory = factory;
            _factory.ResetMocks();
            _client = factory.CreateClient();
            EverythingExists();
        }

        // The happy path: category, manufacturer and local agent exist, the SKU and barcodes are free,
        // the sequence hands out internal barcodes, and "saving" returns the product with a row version.
        private void EverythingExists()
        {
            _factory.CategoryRepository
                .Setup(r => r.GetByIdAsync(It.IsAny<CategoryId>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Category.Create(CategoryId.From(ExistingCategoryId), "Medicines", "Medicines"), RowVersion));

            _factory.ManufacturerRepository
                .Setup(r => r.ExistsAndActiveAsync(It.IsAny<ManufacturerId>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            _factory.LocalAgentRepository
                .Setup(r => r.ExistsAndActiveAsync(It.IsAny<LocalAgentId>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            _factory.ProductRepository
                .Setup(r => r.ExistsBySkuAsync(It.IsAny<SKU>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _factory.SequenceGenerator
                .Setup(g => g.GetNextBarcodeSequenceAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(1000L);

            _factory.ProductRepository
                .Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Product product, CancellationToken _) => ((Product?)product, (byte[]?)RowVersion));
        }

        private static StringContent ValidBody(string tradeName = "Panadol Extra") => new($$"""
        {
          "productInformation": {
            "tradeName": "{{tradeName}}",
            "sku": "PANADOL-EXTRA-01",
            "categoryId": "{{ExistingCategoryId}}",
            "manufacturerId": "{{Guid.NewGuid()}}",
            "localAgentId": "{{Guid.NewGuid()}}",
            "template": "BoxWithStripsAndUnits",
            "image": { "storageKey": "k", "fileName": "p.png", "mimeType": "image/png" },
            "requiresExpiryTracking": true,
            "canBeReturnedIfOpened": false,
            "nearExpiryThresholdInDays": 120
          },
          "packaging": { "stripsPerBox": 10, "unitsPerStrip": 12, "smallUnit": "Disc" }
        }
        """, Encoding.UTF8, "application/json");

        [Fact]
        public async Task Should_Return201WithLocation_When_RequestIsValid()
        {
            var response = await _client.PostAsync("/api/products", ValidBody());

            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            var id = body.GetProperty("productId").GetString();
            id.Should().NotBeNullOrEmpty();                                             // plain Guid string
            response.Headers.Location!.AbsolutePath.Should().Be($"/api/products/{id}"); // built from the named route
            body.GetProperty("rowVersion").GetString().Should().Be("AAAAAAAACCE=");
        }

        [Fact]
        public async Task Should_Return409AndNotSave_When_TheSkuAlreadyExists()
        {
            _factory.ProductRepository
                .Setup(r => r.ExistsBySkuAsync(It.IsAny<SKU>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var response = await _client.PostAsync("/api/products", ValidBody());

            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
            _factory.ProductRepository.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Should_Return404_When_TheCategoryDoesNotExist()
        {
            _factory.CategoryRepository
                .Setup(r => r.GetByIdAsync(It.IsAny<CategoryId>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(((Category?)null, (byte[]?)null));

            var response = await _client.PostAsync("/api/products", ValidBody());

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Should_Return400AndNotSave_When_TheTradeNameIsBlank()
        {
            var response = await _client.PostAsync("/api/products", ValidBody(tradeName: ""));

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
            problem.GetProperty("errors").GetArrayLength().Should().BeGreaterThan(0);
            _factory.ProductRepository.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
