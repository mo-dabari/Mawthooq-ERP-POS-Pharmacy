using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.DTOs;

namespace Mawthooq.Application.Products.Commands.UseCases.CreateProduct
{
    public record class CreateProductRequest(

        BasicInformation ProductInformation,

        PackagingInformation Packaging,

        List<UserUnitBarcodeDto>? UserBarcodes);
}

