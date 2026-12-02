using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mawthooq.Application.Products.Queries.Common.Pagination
{
    public static class PagingMath
    {
        public static int PagesCount(int totalItems, int pageSize)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize, nameof(pageSize));

            return totalItems / pageSize + (totalItems % pageSize == 0 ? 0 : 1);
        }
    }
}
