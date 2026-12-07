using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Mawthooq.Application.Categories.Commands.DTOs;
using Mawthooq.Application.LocalAgents.DTOs;
using Mawthooq.Application.Manufacturers.DTOs;
using Mawthooq.Application.Products.Commands.DTOs;

namespace Mawthooq.Presentation.Shared.Json
{
    public static class MawthooqJsonExtensions
    {
        /// <summary>
        /// One JSON convention for every host (Controllers and Minimal API):
        /// camelCase, enums as strings (integers rejected), Id DTOs and SkuDto as plain values.
        /// </summary>
        public static JsonSerializerOptions ConfigureMawthooqJson(this JsonSerializerOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;

            options.Converters.Add(new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false));

            options.Converters.Add(new GuidIdConverter<ProductIdDto>(g => new ProductIdDto(g), d => d.Value));
            options.Converters.Add(new GuidIdConverter<PackagingVersionIdDto>(g => new PackagingVersionIdDto(g), d => d.Value));
            options.Converters.Add(new GuidIdConverter<CategoryIdDto>(g => new CategoryIdDto(g), d => d.Value));
            options.Converters.Add(new GuidIdConverter<ManufacturerIdDto>(g => new ManufacturerIdDto(g), d => d.Value));
            options.Converters.Add(new GuidIdConverter<LocalAgentIdDto>(g => new LocalAgentIdDto(g), d => d.Value));

            options.Converters.Add(new StringValueConverter<SkuDto>(s => new SkuDto(s), d => d.Value));

            return options;
        }
    }
}
