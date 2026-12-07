using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Api.Controller.Controllers.Products.Queries.GetProductDetailsByGUID;
using Mawthooq.Application.Products.Commands.UseCases.CreateProduct;
using Mawthooq.Presentation.Shared.Common.Products;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Commands.CreateProduct
{
    [ApiController]
    [Route("api/products")]
    public class CreateProductController : ControllerBase
    {
        private readonly CreateProductUseCase _createProductUseCase;

        public CreateProductController(CreateProductUseCase createProductUseCase)
        {
            ArgumentNullException.ThrowIfNull(createProductUseCase, nameof(createProductUseCase));
            _createProductUseCase = createProductUseCase;
        }

        [HttpPost]
        public async Task<ActionResult<CreateProductResponse>> Add([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
        {
            var response = await _createProductUseCase.ExecuteAsync(request, cancellationToken);

            if (response.RowVersion is null)
                return BadRequest("Failed to create product.");

            return CreatedAtRoute(
                ProductRouteNames.GetById,
                new { id = response.ProductId.Value },
                response);
        }
    }
}
