using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.DTOs;
using Mawthooq.Application.Products.Commands.UseCases.ActivateProduct;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.ActivateProduct
{
    [ApiController]
    [Route("api/products")]
    public class ActivateProductController : ControllerBase
    {
        private readonly ActivateProductUseCase _activateProductUseCase;

        public ActivateProductController(ActivateProductUseCase activateProductUseCase)
        {
            ArgumentNullException.ThrowIfNull(activateProductUseCase, nameof(activateProductUseCase));
            _activateProductUseCase = activateProductUseCase;
        }

        [HttpPut("{id}/activate")]
        public async Task<ActionResult<ActivateProductResponse>> Activate(Guid id, ActivateProductRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _activateProductUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
