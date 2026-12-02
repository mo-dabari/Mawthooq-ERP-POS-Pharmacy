using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Application.Products.Queries.Common.Pagination;
using Xunit;

namespace Mawthooq.Application.Tests.Products.Queries.Common.Pagination
{
    public class PagingMathTests
    {
        [Theory]
        [InlineData(0, 20, 0)]
        [InlineData(1, 20, 1)]
        [InlineData(20, 20, 1)]
        [InlineData(21, 20, 2)]
        [InlineData(100, 100, 1)]
        [InlineData(101, 100, 2)]
        public void Should_ReturnCeilingOfDivision_When_ItemsExist(int totalItems, int pageSize, int expected)
        {
            PagingMath.PagesCount(totalItems, pageSize).Should().Be(expected);
        }

        [Theory]
        [InlineData(5100, 20, 255)]
        [InlineData(5101, 20, 256)]
        [InlineData(5121, 20, 257)]
        [InlineData(100000, 20, 5000)]
        public void Should_NotOverflow_When_PagesExceed255(int totalItems, int pageSize, int expected)
        {
            PagingMath.PagesCount(totalItems, pageSize).Should().Be(expected);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Should_ThrowArgumentOutOfRangeException_When_PageSizeIsNotPositive(int pageSize)
        {
            var act = () => PagingMath.PagesCount(10, pageSize);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }
    }
}
