using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Common.Exceptions;
using Mawthooq.Application.Common.Validation;

namespace Mawthooq.Application.Products.Commands.UseCases.ChangeProductCategory
{
    public static class ChangeProductCategoryValidator
    {
        public static void Validate(ChangeProductCategoryRequest request)
        {
            List<string> errors = new();

            GuidValidator.ValidateAndCollect(request.ProductId, nameof(request.ProductId), errors);

            GuidValidator.ValidateAndCollect(request.CategoryId, nameof(request.CategoryId), errors);

            RowVersionValidator.ValidateAndCollect(request.RowVersion, errors);

            if (errors.Count > 0)
                throw new ValidationException(errors);
        }
    }
}
