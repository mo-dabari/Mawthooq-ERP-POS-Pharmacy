using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.DeactivatePackagingVersion;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.DeactivatePackagingVersion
{
    [ApiController]
    [Route("api/products")]
    public class DeactivatePackagingVersionController : ControllerBase
    {
        private readonly DeactivatePackagingVersionUseCase _deactivatePackagingVersionUseCase;

        public DeactivatePackagingVersionController(DeactivatePackagingVersionUseCase deactivatePackagingVersionUseCase)
        {
            ArgumentNullException.ThrowIfNull(deactivatePackagingVersionUseCase, nameof(deactivatePackagingVersionUseCase));
            _deactivatePackagingVersionUseCase = deactivatePackagingVersionUseCase;
        }

        [HttpPut("{id}/packaging-versions/deactivate")]
        public async Task<ActionResult<DeactivatePackagingVersionResponse>> Deactivate(Guid id, DeactivatePackagingVersionRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _deactivatePackagingVersionUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
