using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Application.Products.Exceptions;
using Mawthooq.Application.Products.Queries.Common.Pagination;
using Xunit;

namespace Mawthooq.Application.Tests.Products.Queries.Common.Pagination
{
    public class PageGuardTests
    {
        private static PagedResult<int> Result(int itemsCount, int page) =>
            new(Enumerable.Range(1, itemsCount).ToList(), itemsCount, page, 20, itemsCount == 0 ? 0 : 1);

        [Fact]
        public void Should_NotThrow_When_FirstPageIsEmpty()
        {
            var act = () => PageGuard.EnsurePageExists(Result(0, 1), 1);
            act.Should().NotThrow();
        }

        [Fact]
        public void Should_NotThrow_When_LaterPageHasItems()
        {
            var act = () => PageGuard.EnsurePageExists(Result(5, 3), 3);
            act.Should().NotThrow();
        }

        [Theory]
        [InlineData(2)]
        [InlineData(50)]
        public void Should_ThrowPageNotFoundException_When_LaterPageIsEmpty(int page)
        {
            var act = () => PageGuard.EnsurePageExists(Result(0, page), page);
            act.Should().Throw<PageNotFoundException>();
        }
    }
}
