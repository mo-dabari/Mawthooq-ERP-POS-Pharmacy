using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mawthooq.Application.Products.Queries.Common.Pagination
{
    public  record PagedResult<T>
    (
        IReadOnlyList<T> Items,

        int TotalItems,

        int PageNumber,

        int PageSize,

        int PagesCount
    );
}
