using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Mawthooq.Application.Categories.Commands.DTOs;
using Mawthooq.Application.Products.Commands.DTOs;
using Mawthooq.Domain.Products.Enums;
using Mawthooq.Presentation.Shared.Json;
using Xunit;

namespace Mawthooq.Presentation.Shared.Tests
{
    public class JsonConventionTests
    {
        private static readonly JsonSerializerOptions Options =
            new JsonSerializerOptions(JsonSerializerDefaults.Web).ConfigureMawthooqJson();

        private sealed record Sample(ProductIdDto ProductId, SkuDto Sku, UnitOfMeasure Unit);

        [Fact]
        public void Should_WriteIdAsPlainGuidString_When_Serializing()
        {
            var id = Guid.NewGuid();

            var json = JsonSerializer.Serialize(new Sample(new ProductIdDto(id), new SkuDto("PROD-0001"), UnitOfMeasure.Box), Options);

            json.Should().Contain($"\"productId\":\"{id}\"");
            json.Should().Contain("\"sku\":\"PROD-0001\"");
            json.Should().Contain("\"unit\":\"Box\"");
        }

        [Fact]
        public void Should_ReadIdFromPlainGuidString_When_Deserializing()
        {
            var id = Guid.NewGuid();
            var json = $"{{\"productId\":\"{id}\",\"sku\":\"PROD-0001\",\"unit\":\"Box\"}}";

            var result = JsonSerializer.Deserialize<Sample>(json, Options);

            result!.ProductId.Value.Should().Be(id);
            result.Sku.Value.Should().Be("PROD-0001");
            result.Unit.Should().Be(UnitOfMeasure.Box);
        }

        [Fact]
        public void Should_ThrowJsonException_When_IdIsNotAGuid()
        {
            var json = "{\"productId\":\"abc\",\"sku\":\"PROD-0001\",\"unit\":\"Box\"}";

            var act = () => JsonSerializer.Deserialize<Sample>(json, Options);

            act.Should().Throw<JsonException>();
        }

        [Fact]
        public void Should_ThrowJsonException_When_IdIsAnObject()
        {
            var json = $"{{\"productId\":{{\"value\":\"{Guid.NewGuid()}\"}},\"sku\":\"PROD-0001\",\"unit\":\"Box\"}}";

            var act = () => JsonSerializer.Deserialize<Sample>(json, Options);

            act.Should().Throw<JsonException>();
        }

        [Theory]
        [InlineData("4")]
        [InlineData("\"4\"")]
        [InlineData("99")]
        [InlineData("\"Boxx\"")]
        public void Should_ThrowJsonException_When_EnumIsNotAKnownName(string unitJson)
        {
            var json = $"{{\"productId\":\"{Guid.NewGuid()}\",\"sku\":\"PROD-0001\",\"unit\":{unitJson}}}";

            var act = () => JsonSerializer.Deserialize<Sample>(json, Options);

            act.Should().Throw<JsonException>();
        }

        [Fact]
        public void Should_RoundTripCategoryId_When_UsingTheSameOptions()
        {
            var id = new CategoryIdDto(Guid.NewGuid());

            var back = JsonSerializer.Deserialize<CategoryIdDto>(JsonSerializer.Serialize(id, Options), Options);

            back.Should().Be(id);
        }
    }
}
