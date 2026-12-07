using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.AllowReturnIfOpened;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.AllowReturnIfOpened
{
    [ApiController]
    [Route("api/products")]
    public class AllowReturnIfOpenedController : ControllerBase
    {
        private readonly AllowReturnIfOpenedUseCase _allowReturnIfOpenedUseCase;

        public AllowReturnIfOpenedController(AllowReturnIfOpenedUseCase allowReturnIfOpenedUseCase)
        {
            ArgumentNullException.ThrowIfNull(allowReturnIfOpenedUseCase, nameof(allowReturnIfOpenedUseCase));
            _allowReturnIfOpenedUseCase = allowReturnIfOpenedUseCase;
        }

        [HttpPut("{id}/allow-return-if-opened")]
        public async Task<ActionResult<AllowReturnIfOpenedResponse>> allowReturnIfOpened(Guid id, AllowReturnIfOpenedRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _allowReturnIfOpenedUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
