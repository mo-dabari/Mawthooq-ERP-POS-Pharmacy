using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Application.Common.Exceptions;
using Mawthooq.Presentation.Shared.Common;
using Xunit;

namespace Mawthooq.Presentation.Shared.Tests.Common
{
    public class RouteIdsTests
    {
        [Fact]
        public void Should_NotThrow_When_IdsAreEqual()
        {
            var id = Guid.NewGuid();

            var act = () => RouteIds.EnsureMatches(id, id, "ProductId");

            act.Should().NotThrow();
        }

        [Fact]
        public void Should_NotThrow_When_BodyIdIsMissing()
        {
            var act = () => RouteIds.EnsureMatches(Guid.NewGuid(), null, "ProductId");

            act.Should().NotThrow();
        }

        [Fact]
        public void Should_ThrowValidationException_When_IdsDiffer()
        {
            var act = () => RouteIds.EnsureMatches(Guid.NewGuid(), Guid.NewGuid(), "ProductId");

            act.Should().Throw<ValidationException>()
                .Which.Errors.Should().ContainSingle().Which.Should().Contain("ProductId");
        }
    }
}
