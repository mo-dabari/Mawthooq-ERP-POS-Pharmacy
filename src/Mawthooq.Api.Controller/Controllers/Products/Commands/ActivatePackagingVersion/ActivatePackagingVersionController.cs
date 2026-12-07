using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.ActivatePackagingVersion;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.ActivatePackagingVersion
{
    [ApiController]
    [Route("api/products")]
    public class ActivatePackagingVersionController : ControllerBase
    {
        private readonly ActivatePackagingVersionUseCase _activatePackagingVersionUseCase;

        public ActivatePackagingVersionController(ActivatePackagingVersionUseCase activatePackagingVersionUseCase)
        {
            ArgumentNullException.ThrowIfNull(activatePackagingVersionUseCase, nameof(activatePackagingVersionUseCase));
            _activatePackagingVersionUseCase = activatePackagingVersionUseCase;
        }

        [HttpPut("{id}/packaging-versions/activate")]
        public async Task<ActionResult<ActivatePackagingVersionResponse>> Activate(Guid id, ActivatePackagingVersionRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _activatePackagingVersionUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
