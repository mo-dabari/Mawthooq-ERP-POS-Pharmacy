using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Application.Products.Queries.Common.Enums;
using Mawthooq.Application.Products.Queries.Common.Pagination;
using Mawthooq.Application.Products.Queries.UseCases.GetProducts;
using Mawthooq.Application.Products.Queries.UseCases.GetProducts.Enums;
using Moq;
using Xunit;

namespace Mawthooq.Api.Controller.Tests.Queries.ProductListEndpoint
{
    public class ProductListEndpointTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;
        private readonly HttpClient _client;

        public ProductListEndpointTests(ApiFactory factory)
        {
            _factory = factory;
            _factory.ResetMocks();
            _client = factory.CreateClient();
        }

        private void RepositoryReturnsNoItems(int page) =>
            _factory.ListRepository
                .Setup(r => r.GetProductsAsync(It.IsAny<GetProductsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<GetProductsItemDto>(new List<GetProductsItemDto>(), 0, page, 20, 0));

        [Fact]
        public async Task Should_Return200WithEmptyItems_When_FirstPageIsEmpty()
        {
            RepositoryReturnsNoItems(page: 1);

            var response = await _client.GetAsync("/api/products?searchText=zzzzzz");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            body.GetProperty("items").GetArrayLength().Should().Be(0);
        }

        [Fact]
        public async Task Should_Return404_When_PageIsPastTheLastPage()
        {
            RepositoryReturnsNoItems(page: 50);

            var response = await _client.GetAsync("/api/products?page=50");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Should_PassEveryQueryStringOptionToTheQuery_When_RequestIsValid()
        {
            GetProductsQuery? captured = null;
            _factory.ListRepository
                .Setup(r => r.GetProductsAsync(It.IsAny<GetProductsQuery>(), It.IsAny<CancellationToken>()))
                .Callback<GetProductsQuery, CancellationToken>((q, _) => captured = q)
                .ReturnsAsync(new PagedResult<GetProductsItemDto>(new List<GetProductsItemDto>(), 0, 1, 5, 0));

            await _client.GetAsync("/api/products?searchText=abc&pageSize=5&sortBy=Sku&sortDirection=Desc&status=All");

            // If an action has no parameter for a query-string key, ASP.NET silently ignores it.
            captured.Should().NotBeNull();
            captured!.SearchText.Should().Be("abc");
            captured.PageSize.Should().Be(5);
            captured.SortBy.Should().Be(ProductSortBy.Sku);
            captured.SortDirection.Should().Be(SortDirection.Desc);
            captured.FilterByStatus.Should().Be(ProductStatusFilter.All);
        }

        [Theory]
        [InlineData("pageSize=500")]
        [InlineData("pageSize=0")]
        [InlineData("page=0")]
        public async Task Should_Return400AndSkipTheDatabase_When_PagingIsOutOfRange(string queryString)
        {
            var response = await _client.GetAsync($"/api/products?{queryString}");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            _factory.ListRepository.Verify(
                r => r.GetProductsAsync(It.IsAny<GetProductsQuery>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
