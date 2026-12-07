using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.DiscontinueProduct;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.DiscontinueProduct
{
    [ApiController]
    [Route("api/products")]
    public class DeactivateProductController : ControllerBase
    {
        private readonly DiscontinueProductUseCase _discontinueProductUseCase;

        public DeactivateProductController(DiscontinueProductUseCase discontinueProductUseCase)
        {
            ArgumentNullException.ThrowIfNull(discontinueProductUseCase, nameof(discontinueProductUseCase));
            _discontinueProductUseCase = discontinueProductUseCase;
        }

        [HttpPut("{id}/deactivate")]
        public async Task<ActionResult<DiscontinueProductResponse>> Deactivate(Guid id, DiscontinueProductRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _discontinueProductUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
