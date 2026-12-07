using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Application.Categories.Commands.DTOs;
using Mawthooq.Application.Common.DTOs;
using Mawthooq.Application.LocalAgents.DTOs;
using Mawthooq.Application.Manufacturers.DTOs;
using Mawthooq.Application.Products.Commands.DTOs;
using Mawthooq.Application.Products.Queries.UseCases.GetProductDetails;
using Mawthooq.Domain.SharedKernel.Enums;
using Moq;
using Xunit;

namespace Mawthooq.Api.Controller.Tests.Queries.ProductDetailsEndpoint
{
    public class ProductDetailsEndpointTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;
        private readonly HttpClient _client;

        public ProductDetailsEndpointTests(ApiFactory factory)
        {
            _factory = factory;
            _factory.ResetMocks();
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Should_Return200WithPlainIdsAndStringEnums_When_ProductExists()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            _factory.DetailsRepository
                .Setup(r => r.GetProductDetailsAsync(
                    It.Is<GetProductDetailsQuery>(q => q.ProductId.Value == productId),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GetProductDetailsDto(
                    new ProductIdDto(productId), "Panadol", "PROD-0001",
                    new CategoryIdDto(categoryId), "Medicines",
                    new ManufacturerIdDto(Guid.NewGuid()), "GSK",
                    new LocalAgentIdDto(Guid.NewGuid()), "Agent",
                    true, false, 90, Status.Active,
                    new ImageDto("key", "p.png", "image/png"),
                    new List<PackagingVersionDto>(),
                    new byte[] { 0, 0, 0, 0, 0, 0, 8, 33 }));

            var response = await _client.GetAsync($"/api/products/{productId}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            body.GetProperty("productId").GetString().Should().Be(productId.ToString());     // not { "value": ... }
            body.GetProperty("categoryId").GetString().Should().Be(categoryId.ToString());
            body.GetProperty("status").GetString().Should().Be("Active");                    // not 1
            body.GetProperty("rowVersion").GetString().Should().Be("AAAAAAAACCE=");          // base64
        }

        [Fact]
        public async Task Should_Return404_When_ProductDoesNotExist()
        {
            var response = await _client.GetAsync($"/api/products/{Guid.NewGuid()}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Should_Return400WithErrors_When_IdIsAnEmptyGuid()
        {
            // The first bug we saw: this used to be a 500 because nothing translated the ValidationException.
            var response = await _client.GetAsync($"/api/products/{Guid.Empty}");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            body.GetProperty("errors").GetArrayLength().Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task Should_Return404_When_IdIsNotAGuid()
        {
            // The {id:guid} route constraint means the route does not match at all.
            var response = await _client.GetAsync("/api/products/abc");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}
