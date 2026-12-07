using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Queries.Common.Enums;
using Mawthooq.Application.Products.Queries.Common.Pagination;
using Mawthooq.Application.Products.Queries.UseCases.GetProducts;
using Mawthooq.Application.Products.Queries.UseCases.GetProducts.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Queries.GetProducts
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly GetProductListHandler _getProductListHandler;

        public ProductsController(GetProductListHandler getProductListHandler)
        {
            ArgumentNullException.ThrowIfNull(getProductListHandler, nameof(getProductListHandler));
            _getProductListHandler = getProductListHandler;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<GetProductsItemDto>>> GetProducts(
            [FromQuery] string? searchText,
            [FromQuery] Guid? categoryId,
            [FromQuery] Guid? manufacturerId,
            [FromQuery] ProductStatusFilter status = ProductStatusFilter.ActiveOnly,
            [FromQuery] ProductSortBy sortBy = ProductSortBy.TradeName,
            [FromQuery] SortDirection sortDirection = SortDirection.Asc,
            [FromQuery] int page = PagingDefaults.FirstPage,
            [FromQuery] int pageSize = PagingDefaults.DefaultPageSize,
            CancellationToken cancellationToken = default)
        {
            var query = new GetProductsQuery(
                SearchText: searchText,
                FilterByCategoryId: categoryId,
                FilterByManufacturerId: manufacturerId,
                FilterByStatus: status,
                SortBy: sortBy,
                SortDirection: sortDirection,
                PageNumber: page,
                PageSize: pageSize);

            var pagedResult = await _getProductListHandler.HandleAsync(query, cancellationToken);

            return Ok(pagedResult);
        }
    }
}
