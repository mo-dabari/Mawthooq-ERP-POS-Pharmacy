using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.DTOs;
using Mawthooq.Application.Products.Queries.UseCases.GetProductDetails;
using Mawthooq.Presentation.Shared.Common.Products;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Queries.GetProductDetailsByGUID
{
    [ApiController]
    [Route("api/products")]
    public class ProductDetailsController : ControllerBase
    {
        private readonly GetProductDetailsHandler _getProductDetailsHandler;

        public ProductDetailsController(GetProductDetailsHandler getProductDetailsHandler)
        {
            ArgumentNullException.ThrowIfNull(getProductDetailsHandler, nameof(getProductDetailsHandler));
            _getProductDetailsHandler = getProductDetailsHandler;
        }

        [HttpGet("{id:guid}", Name = ProductRouteNames.GetById)]
        public async Task<ActionResult<GetProductDetailsDto>> GetById(Guid id, CancellationToken cancellationToke)
        {
            var query = new GetProductDetailsQuery(new ProductIdDto(id));

            var product = await _getProductDetailsHandler.HandleAsync(query, cancellationToke);

            return product is null ? NotFound() : Ok(product);
        }
    }
}
