using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Domain.Products.Enums;

namespace Mawthooq.Application.Products.Commands.DTOs
{
    public record class PackagingInformation(
        int? TotalUnitsPerBox,
        UnitOfMeasure? DirectUnit,
        int? StripsPerBox,
        int? UnitsPerStrip,
        int? InnerBoxesPerOuterBox,
        int? PiecesPerInnerBox,
        UnitOfMeasure? SmallUnit
    );
}
