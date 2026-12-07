using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Commands.Mappers;
using Mawthooq.Application.Products.Exceptions;
using Mawthooq.Domain.Products;
using Mawthooq.Domain.Products.ValueObjects;

namespace Mawthooq.Application.Products.Commands.UseCases.DiscontinueProduct
{
    public class DiscontinueProductUseCase
    {
        private readonly IProductRepository _productRepository;
        public DiscontinueProductUseCase(IProductRepository productRepository)
        {
            ArgumentNullException.ThrowIfNull(productRepository, nameof(productRepository));
            _productRepository = productRepository;
        }

        public async Task<DiscontinueProductResponse> ExecuteAsync(DiscontinueProductRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));

            DiscontinueProductValidator.Validate(request);

            var (product, _) = await _productRepository.GetByIdAsync(ProductId.From(request.ProductId), cancellationToken);

            if (product is null)
                throw new ProductNotFoundException(request.ProductId);

            product.Deactivate();

            var newRowVersion = await _productRepository.UpdateAsync(product, request.RowVersion, cancellationToken);

            return new DiscontinueProductResponse(
                product.ProductId.ToDto(),
                product.TradeName,
                product.Status,
                newRowVersion);
        }
    }
}
