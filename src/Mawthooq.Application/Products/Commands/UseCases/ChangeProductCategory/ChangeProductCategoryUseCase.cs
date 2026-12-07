using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mawthooq.Application.Categories.Commands.Mappers;
using Mawthooq.Application.Categories.Exceptions;
using Mawthooq.Application.Products.Commands.Mappers;
using Mawthooq.Application.Products.Exceptions;
using Mawthooq.Domain.Categories;
using Mawthooq.Domain.Categories.ValueObjects;
using Mawthooq.Domain.Products;
using Mawthooq.Domain.Products.ValueObjects;

namespace Mawthooq.Application.Products.Commands.UseCases.ChangeProductCategory
{
    public class ChangeProductCategoryUseCase
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ChangeProductCategoryUseCase(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            ArgumentNullException.ThrowIfNull(productRepository, nameof(productRepository));
            ArgumentNullException.ThrowIfNull(categoryRepository, nameof(categoryRepository));

            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<ChangeProductCategoryResponse> ExecuteAsync(ChangeProductCategoryRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));

            ChangeProductCategoryValidator.Validate(request);

            var (product, _) = await _productRepository.GetByIdAsync(ProductId.From(request.ProductId), cancellationToken);

            if (product is null)
                throw new ProductNotFoundException(request.ProductId);

            var categoryId = CategoryId.From(request.CategoryId);

            var newCategoryExists = await _categoryRepository.ExistsAndActiveAsync(categoryId, cancellationToken);

            if (!newCategoryExists)
                throw new CategoryNotFoundException(request.CategoryId);

            product.ChangeCategory(categoryId);
            var RowVersion = await _productRepository.UpdateAsync(product, request.RowVersion, cancellationToken);

            return new ChangeProductCategoryResponse(
                product.ProductId.ToDto(),
                product.CategoryId.ToDto(),
                RowVersion);
        }
    }
}
