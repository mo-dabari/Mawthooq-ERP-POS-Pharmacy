using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Common.Exceptions;
using Mawthooq.Application.Common.Validation;
using Mawthooq.Application.Products.Queries.Common.Enums;
using Mawthooq.Application.Products.Queries.Common.Pagination;

namespace Mawthooq.Application.Products.Queries.UseCases.SearchProducts
{
    public static class SearchProductsQueryValidator
    {
        public static void Validate(SearchProductsQuery query)
        {
            List<string> errors = new();

            if (query.SearchBy == ProductSearchBy.InternalBarcode)
            {
                StringValidator.ValidateAndCollect(
                    query.SearchText,
                    nameof(query.SearchText),
                    4,
                    9,
                    errors);
            }
            else if (query.SearchBy == ProductSearchBy.TradeName)
            {
                StringValidator.ValidateAndCollect(
                    query.SearchText,
                    nameof(query.SearchText),
                    1,
                    30,
                    errors);
            }

            else if (query.SearchBy == ProductSearchBy.Sku)
            {
                StringValidator.ValidateAndCollect(
                    query.SearchText,
                    nameof(query.SearchText),
                    1,
                    50,
                    errors);
            }

            EnumValidator.ValidateAndCollect(query.SearchBy, nameof(query.SearchBy), errors);

            RangeValidator.ValidateRange(
                query.PageNumber,
                1,
                PagingDefaults.MaxResultsLimit,
                nameof(query.PageNumber),
                errors);

                RangeValidator.ValidateRange(
                query.PageSize,
                1,
                PagingDefaults.MaxPageSize,
                nameof(query.PageSize),
                errors);

            if (errors.Count > 0) throw new ValidationException(errors);
        }
    }
}
