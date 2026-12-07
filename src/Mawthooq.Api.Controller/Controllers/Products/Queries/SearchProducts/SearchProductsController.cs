using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Queries.Common.Enums;
using Mawthooq.Application.Products.Queries.Common.Pagination;
using Mawthooq.Application.Products.Queries.UseCases.SearchProducts;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Queries.SearchProducts
{
    [ApiController]
    [Route("api/products")]
    public class SearchProductsController : ControllerBase
    {
        private readonly SearchProductsHandler _searchProductsHandler;

        public SearchProductsController(SearchProductsHandler searchProductsHandler)
        {
            ArgumentNullException.ThrowIfNull(searchProductsHandler, nameof(searchProductsHandler));
            _searchProductsHandler = searchProductsHandler;
        }

        [HttpGet("search")]
        public async Task<ActionResult<PagedResult<SearchProductDto>>> GetProductsBySearch([FromQuery] string searchText, [FromQuery] ProductSearchBy searchBy, [FromQuery] int page = PagingDefaults.FirstPage)
        {
            var query = new SearchProductsQuery(SearchText: searchText, SearchBy: searchBy, PageNumber: page);

            var productsResult = await _searchProductsHandler.HandleAsync(query);

            // if (productsResult.TotalItems == 0)
            //     return NotFound();

            return Ok(productsResult);
        }
    }
}
