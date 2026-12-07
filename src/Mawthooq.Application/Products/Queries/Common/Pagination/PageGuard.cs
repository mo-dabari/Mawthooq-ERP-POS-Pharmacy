using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Exceptions;

namespace Mawthooq.Application.Products.Queries.Common.Pagination
{
    public static class PageGuard
    {
        public static void EnsurePageExists<T>(PagedResult<T> result, int pageNumber)
        {
            ArgumentNullException.ThrowIfNull(result, nameof(result));

            if (pageNumber > PagingDefaults.FirstPage && result.Items.Count == 0)
                throw new PageNotFoundException(pageNumber);
        }
    }
}
