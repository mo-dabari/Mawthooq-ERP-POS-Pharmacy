using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.RemoveCompanyBarcodeToUnit;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.RemoveCompanyBarcodeToUnit
{
    [ApiController]
    [Route("api/products")]
    public class RemoveCompanyBarcodeToUnitController : ControllerBase
    {
        private readonly RemoveCompanyBarcodeToUnitUseCase _removeCompanyBarcodeToUnitUseCase;

        public RemoveCompanyBarcodeToUnitController(RemoveCompanyBarcodeToUnitUseCase removeCompanyBarcodeToUnitUseCase)
        {
            ArgumentNullException.ThrowIfNull(removeCompanyBarcodeToUnitUseCase, nameof(removeCompanyBarcodeToUnitUseCase));
            _removeCompanyBarcodeToUnitUseCase = removeCompanyBarcodeToUnitUseCase;
        }

        [HttpPost("{id}/packaging-versions/units/barcodes/remove")]
        public async Task<ActionResult<RemoveCompanyBarcodeToUnitResponse>> Remove(Guid id, RemoveCompanyBarcodeToUnitRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _removeCompanyBarcodeToUnitUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
