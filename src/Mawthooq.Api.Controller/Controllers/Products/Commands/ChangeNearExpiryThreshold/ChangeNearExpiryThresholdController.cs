using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.ChangeNearExpiryThreshold;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.ChangeNearExpiryThreshold
{
    [ApiController]
    [Route("api/products")]
    public class ChangeNearExpiryThresholdController : ControllerBase
    {
        private readonly ChangeNearExpiryThresholdUseCase _changeNearExpiryThresholdUseCase;

        public ChangeNearExpiryThresholdController(ChangeNearExpiryThresholdUseCase changeNearExpiryThresholdUseCase)
        {
            ArgumentNullException.ThrowIfNull(changeNearExpiryThresholdUseCase, nameof(changeNearExpiryThresholdUseCase));
            _changeNearExpiryThresholdUseCase = changeNearExpiryThresholdUseCase;
        }

        [HttpPut("{id}/near-expiry-threshold")]
        public async Task<ActionResult<ChangeNearExpiryThresholdResponse>> Change(Guid id, ChangeNearExpiryThresholdRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _changeNearExpiryThresholdUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
