using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Application.Products.Exceptions;
using Mawthooq.Application.Products.Queries.Common.Pagination;
using Mawthooq.Application.Products.Queries.UseCases.GetProducts;
using Moq;
using Xunit;

namespace Mawthooq.Application.Tests.Products.Queries.UseCases
{
    public class GetProductListHandlerPagingTests
    {
        private readonly Mock<IGetProductsQueryRepository> _repository = new();
        private readonly GetProductListHandler _sut;

        public GetProductListHandlerPagingTests()
        {
            _sut = new GetProductListHandler(_repository.Object);
        }

        private void RepositoryReturnsEmptyPage(int page) =>
            _repository
                .Setup(r => r.GetProductsAsync(It.IsAny<GetProductsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<GetProductsItemDto>(new List<GetProductsItemDto>(), 0, page, 20, 0));

        [Fact]
        public async Task Should_ReturnEmptyResult_When_FirstPageIsEmpty()
        {
            RepositoryReturnsEmptyPage(1);

            var result = await _sut.HandleAsync(new GetProductsQuery());

            result.Items.Should().BeEmpty();
        }

        [Fact]
        public async Task Should_ThrowPageNotFoundException_When_PageIsPastTheLastPage()
        {
            RepositoryReturnsEmptyPage(50);

            var act = () => _sut.HandleAsync(new GetProductsQuery(PageNumber: 50));

            await act.Should().ThrowAsync<PageNotFoundException>();
        }

        [Fact]
        public async Task Should_ThrowValidationExceptionAndSkipRepository_When_PageSizeIsAboveTheLimit()
        {
            var act = () => _sut.HandleAsync(new GetProductsQuery(PageSize: PagingDefaults.MaxPageSize + 1));

            await act.Should().ThrowAsync<Mawthooq.Application.Common.Exceptions.ValidationException>();
            _repository.Verify(r => r.GetProductsAsync(It.IsAny<GetProductsQuery>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
