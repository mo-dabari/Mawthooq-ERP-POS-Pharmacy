using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.DTOs;
using Mawthooq.Domain.Products.Enums;

namespace Mawthooq.Application.Products.Commands.UseCases.ActivatePackagingVersion
{
    public record class ActivatePackagingVersionRequest(
        Guid ProductId,
        Guid PackagingVersionId,
        byte[] RowVersion);
}
