using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Application.Products.Queries.UseCases.ScanProductBarcode;
using Mawthooq.Domain.SharedKernel.Enums;
using Moq;
using Xunit;

namespace Mawthooq.Api.Controller.Tests.Queries.ScanEndpoint
{
    public class ScanEndpointTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;
        private readonly HttpClient _client;

        public ScanEndpointTests(ApiFactory factory)
        {
            _factory = factory;
            _factory.ResetMocks();
            _client = factory.CreateClient();
        }

        private void RepositoryFinds(string barcode) =>
            _factory.ScanRepository
                .Setup(r => r.ScanProductBarcodeAsync(
                    It.Is<ScanProductBarcodeQuery>(q => q.Barcode == barcode),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ScanProductBarcodeDto(
                    Guid.NewGuid(), "Panadol", "PROD-0001", Guid.NewGuid(), "Box", 120, barcode, Status.Active));

        [Fact]
        public async Task Should_Return200_When_BarcodeIsAnEan13()
        {
            // The old route had {barcode:int}: a 13-digit value never matched the route.
            RepositoryFinds("6221234567890");

            var response = await _client.GetAsync("/api/products/scan?barcode=6221234567890");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            body.GetProperty("matchedBarcode").GetString().Should().Be("6221234567890");
            body.GetProperty("status").GetString().Should().Be("Active");   // enums are strings
        }

        [Fact]
        public async Task Should_KeepLeadingZeros_When_BarcodeStartsWithZero()
        {
            RepositoryFinds("0123456789012");

            var response = await _client.GetAsync("/api/products/scan?barcode=0123456789012");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Should_Return404_When_BarcodeIsUnknown()
        {
            var response = await _client.GetAsync("/api/products/scan?barcode=9999999999999");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Should_Return400WithErrors_When_BarcodeIsMissing()
        {
            var response = await _client.GetAsync("/api/products/scan");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            body.GetProperty("errors").GetArrayLength().Should().BeGreaterThan(0);
            _factory.ScanRepository.Verify(
                r => r.ScanProductBarcodeAsync(It.IsAny<ScanProductBarcodeQuery>(), It.IsAny<CancellationToken>()),
                Times.Never);   // the validator stops the request before the database
        }

        [Fact]
        public async Task Should_Return404_When_UsingTheOldRoute()
        {
            var response = await _client.GetAsync("/api/ScanProductBarcode?barcode=6221234567890");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}
