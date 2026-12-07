using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.DisallowReturnIfOpened;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.DisallowReturnIfOpened
{
    [ApiController]
    [Route("api/products")]
    public class DisallowReturnIfOpenedController : ControllerBase
    {
        private readonly DisallowReturnIfOpenedUseCase _disallowReturnIfOpenedUseCase;

        public DisallowReturnIfOpenedController(DisallowReturnIfOpenedUseCase disallowReturnIfOpenedUseCase)
        {
            ArgumentNullException.ThrowIfNull(disallowReturnIfOpenedUseCase, nameof(disallowReturnIfOpenedUseCase));
            _disallowReturnIfOpenedUseCase = disallowReturnIfOpenedUseCase;
        }

        [HttpPut("{id}/disallow-return-if-opened")]
        public async Task<ActionResult<DisallowReturnIfOpenedResponse>> Disallow(Guid id, DisallowReturnIfOpenedRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _disallowReturnIfOpenedUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
