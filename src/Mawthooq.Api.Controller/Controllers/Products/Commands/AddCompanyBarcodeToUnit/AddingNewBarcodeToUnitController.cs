using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.AddingNewBarcodeToUnit;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.AddCompanyBarcodeToUnit
{
    [ApiController]
    [Route("api/products")]
    public class AddingNewBarcodeToUnitController : ControllerBase
    {
        private readonly AddingNewBarcodeToUnitUseCase _addingNewBarcodeToUnitUseCase;

        public AddingNewBarcodeToUnitController(AddingNewBarcodeToUnitUseCase addingNewBarcodeToUnitUseCase)
        {
            ArgumentNullException.ThrowIfNull(addingNewBarcodeToUnitUseCase, nameof(addingNewBarcodeToUnitUseCase));
            _addingNewBarcodeToUnitUseCase = addingNewBarcodeToUnitUseCase;
        }

        [HttpPost("{id}/packaging-versions/units/barcodes")]
        public async Task<ActionResult<AddingNewBarcodeToUnitResponse>> Add(Guid id, AddingNewBarcodeToUnitRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _addingNewBarcodeToUnitUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
