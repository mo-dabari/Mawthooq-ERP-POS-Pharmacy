using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Application.Common.Exceptions;
using Mawthooq.Application.Products.Exceptions;
using Mawthooq.Application.Products.Queries.UseCases.ScanProductBarcode;
using Mawthooq.Domain.SharedKernel.Exceptions;
using Moq;
using Xunit;

namespace Mawthooq.Api.Controller.Tests.Common
{
    /// <summary>
    /// The Scan endpoint is only a convenient door: the repository throws what the real layers throw,
    /// and the test checks what the client receives from ApiExceptionHandler.
    /// </summary>
    public class ErrorTranslationTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;
        private readonly HttpClient _client;

        public ErrorTranslationTests(ApiFactory factory)
        {
            _factory = factory;
            _factory.ResetMocks();
            _client = factory.CreateClient();
        }

        private void RepositoryThrows(Exception exception) =>
            _factory.ScanRepository
                .Setup(r => r.ScanProductBarcodeAsync(It.IsAny<ScanProductBarcodeQuery>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

        private Task<HttpResponseMessage> Scan() => _client.GetAsync("/api/products/scan?barcode=6221234567890");

        [Fact]
        public async Task Should_Return409_When_RowVersionIsStale()
        {
            RepositoryThrows(new ConcurrencyConflictException(Guid.NewGuid()));

            (await Scan()).StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task Should_Return409_When_ASkuAlreadyExists()
        {
            RepositoryThrows(new DuplicateSkuException("PROD-0001"));

            (await Scan()).StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task Should_Return404_When_AnyNotFoundExceptionIsThrown()
        {
            RepositoryThrows(new ProductNotFoundException(Guid.NewGuid()));

            (await Scan()).StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Should_Return422_When_ABusinessRuleIsBroken()
        {
            RepositoryThrows(new DomainRuleViolationException("A packaging version with the same units already exists."));

            var response = await Scan();

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
            (await response.Content.ReadAsStringAsync()).Should().Contain("already exists");
        }

        [Fact]
        public async Task Should_Return400_When_AValueIsMalformed()
        {
            RepositoryThrows(new ArgumentException("SKU format is invalid."));

            (await Scan()).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Should_Return500WithoutLeakingTheMessage_When_TheErrorIsOurs()
        {
            RepositoryThrows(new InvalidOperationException("secret connection detail"));

            var response = await Scan();

            response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
            (await response.Content.ReadAsStringAsync()).Should().NotContain("secret connection detail");
        }
    }
}
