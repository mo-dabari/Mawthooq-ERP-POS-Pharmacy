using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.UpdateProductInformation;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.UpdateProductInformation
{
    [ApiController]
    [Route("api/products")]
    public class UpdateProductInformationController : ControllerBase
    {
        private readonly UpdateProductInformationUseCase _updateProductInformationUseCase;

        public UpdateProductInformationController(UpdateProductInformationUseCase updateProductInformationUseCase)
        {
            ArgumentNullException.ThrowIfNull(updateProductInformationUseCase, nameof(updateProductInformationUseCase));
            _updateProductInformationUseCase = updateProductInformationUseCase;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateProductInformationResponse>> Update(Guid id, UpdateProductInformationRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _updateProductInformationUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
