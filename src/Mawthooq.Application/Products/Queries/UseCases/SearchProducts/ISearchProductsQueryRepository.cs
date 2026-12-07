using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Queries.Common.Enums;
using Mawthooq.Application.Products.Queries.Common.Pagination;

namespace Mawthooq.Application.Products.Queries.UseCases.SearchProducts
{
    public interface ISearchProductsQueryRepository
    {
        ProductSearchBy SearchBy { get; }
        Task<PagedResult<SearchProductDto>> SearchProductsAsync(
            SearchProductsQuery query,
            CancellationToken cancellationToken = default);
    }
}
