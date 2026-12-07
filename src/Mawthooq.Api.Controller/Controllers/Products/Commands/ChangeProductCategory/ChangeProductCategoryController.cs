using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.UseCases.ChangeProductCategory;
using Mawthooq.Presentation.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.ChangeProductCategory
{
    [ApiController]
    [Route("api/products")]
    public class ChangeProductCategoryController : ControllerBase
    {
        private readonly ChangeProductCategoryUseCase _changeProductCategoryUseCase;

        public ChangeProductCategoryController(ChangeProductCategoryUseCase changeProductCategoryUseCase)
        {
            ArgumentNullException.ThrowIfNull(changeProductCategoryUseCase, nameof(changeProductCategoryUseCase));
            _changeProductCategoryUseCase = changeProductCategoryUseCase;
        }

        [HttpPut("{id}/category")]
        public async Task<ActionResult<ChangeProductCategoryResponse>> Change(Guid id, ChangeProductCategoryRequest request, CancellationToken cancellationToken)
        {
            RouteIds.EnsureMatches(id, request.ProductId, nameof(request.ProductId));

            var result = await _changeProductCategoryUseCase.ExecuteAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}
