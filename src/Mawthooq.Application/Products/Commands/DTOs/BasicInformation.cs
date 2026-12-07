using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Common.DTOs;
using Mawthooq.Domain.Products.Enums;

namespace Mawthooq.Application.Products.Commands.DTOs
{
    public sealed record BasicInformation(
        string TradeName,
        string Sku,
        Guid CategoryId,
        Guid ManufacturerId,
        Guid LocalAgentId,
        PackagingTemplate Template,
        ImageDto Image,
        bool? RequiresExpiryTracking,
        bool? CanBeReturnedIfOpened,
        int NearExpiryThresholdInDays);
}
