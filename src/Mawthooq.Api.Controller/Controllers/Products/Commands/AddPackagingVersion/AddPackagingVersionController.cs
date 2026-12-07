using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.AddPackagingVersion;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.AddPackagingVersion
{
    [ApiController]
    [Route("api/products")]
    public class AddPackagingVersionController : ControllerBase
    {
        private readonly AddPackagingVersionUseCase _addPackagingVersionUseCase;

        public AddPackagingVersionController(AddPackagingVersionUseCase addPackagingVersionUseCase)
        {
            ArgumentNullException.ThrowIfNull(addPackagingVersionUseCase, nameof(addPackagingVersionUseCase));
            _addPackagingVersionUseCase = addPackagingVersionUseCase;
        }

        [HttpPost("{id}/packaging-versions")]
        public async Task<ActionResult<AddPackagingVersionResponse>> Add(Guid id, AddPackagingVersionRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _addPackagingVersionUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
