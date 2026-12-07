using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Queries.Common.Enums;
using Mawthooq.Application.Products.Queries.Common.Pagination;

namespace Mawthooq.Application.Products.Queries.UseCases.SearchProducts
{
    public class SearchProductsHandler
    {
        private readonly IReadOnlyDictionary<ProductSearchBy, ISearchProductsQueryRepository> _repositories;
        public SearchProductsHandler(IEnumerable<ISearchProductsQueryRepository> repositories)
        {
            ArgumentNullException.ThrowIfNull(repositories, nameof(repositories));

            _repositories = repositories.ToDictionary(repository => repository.SearchBy);
        }

        public async Task<PagedResult<SearchProductDto>> HandleAsync(
            SearchProductsQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query, nameof(query));

            SearchProductsQueryValidator.Validate(query);

            if (!_repositories.TryGetValue(query.SearchBy, out ISearchProductsQueryRepository? repository))
                throw new NotSupportedException($"No search implementation is registered for '{query.SearchBy}'.");

            var result = await repository.SearchProductsAsync(query, cancellationToken);

            PageGuard.EnsurePageExists(result, query.PageNumber);

            return result;
        }
    }
}
