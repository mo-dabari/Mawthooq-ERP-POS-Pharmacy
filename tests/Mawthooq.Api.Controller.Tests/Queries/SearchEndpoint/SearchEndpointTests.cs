using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Application.Products.Queries.Common.Pagination;
using Mawthooq.Application.Products.Queries.UseCases.SearchProducts;
using Mawthooq.Domain.SharedKernel.Enums;
using Moq;
using Xunit;

namespace Mawthooq.Api.Controller.Tests.Queries.SearchEndpoint
{
    public class SearchEndpointTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;
        private readonly HttpClient _client;

        public SearchEndpointTests(ApiFactory factory)
        {
            _factory = factory;
            _factory.ResetMocks();
            _client = factory.CreateClient();
        }

        private void RepositoryReturns(params SearchProductDto[] items) =>
            _factory.SearchRepository
                .Setup(r => r.SearchProductsAsync(It.IsAny<SearchProductsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<SearchProductDto>(items, items.Length, 1, 20, 1));

        [Fact]
        public async Task Should_Return200WithMatches_When_SearchingByName()
        {
            RepositoryReturns(new SearchProductDto(Guid.NewGuid(), "Panadol", "PROD-0001", "1000", "Medicines", Status.Active));

            var response = await _client.GetAsync("/api/products/search?searchText=pana&searchBy=TradeName");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            body.GetProperty("items").GetArrayLength().Should().Be(1);
            body.GetProperty("items")[0].GetProperty("status").GetString().Should().Be("Active");
        }

        [Fact]
        public async Task Should_Return200WithNoItems_When_NothingMatches()
        {
            RepositoryReturns();

            var response = await _client.GetAsync("/api/products/search?searchText=zzzz&searchBy=TradeName");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            body.GetProperty("items").GetArrayLength().Should().Be(0);
        }

        [Fact]
        public async Task Should_Return404_When_PageIsPastTheLastPage()
        {
            _factory.SearchRepository
                .Setup(r => r.SearchProductsAsync(It.IsAny<SearchProductsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<SearchProductDto>(new List<SearchProductDto>(), 0, 9, 20, 0));

            var response = await _client.GetAsync("/api/products/search?searchText=pana&searchBy=TradeName&page=9");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Theory]
        [InlineData("searchBy=Name")]                       // searchText missing
        [InlineData("searchText=pana")]                     // searchBy missing (0 is not a valid value)
        [InlineData("searchText=pana&searchBy=99")]         // undefined enum value
        public async Task Should_Return400AndSkipTheDatabase_When_TheRequestIsIncomplete(string queryString)
        {
            var response = await _client.GetAsync($"/api/products/search?{queryString}");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            _factory.SearchRepository.Verify(
                r => r.SearchProductsAsync(It.IsAny<SearchProductsQuery>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
