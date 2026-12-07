using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Categories.Commands.Mappers;
using Mawthooq.Application.Categories.Exceptions;
using Mawthooq.Application.Common.Mappers;
using Mawthooq.Application.LocalAgents.Exceptions;
using Mawthooq.Application.Manufacturers.Exceptions;
using Mawthooq.Application.Products.Commands.Mappers;
using Mawthooq.Application.Products.Exceptions;
using Mawthooq.Domain.Categories;
using Mawthooq.Domain.Categories.ValueObjects;
using Mawthooq.Domain.LocalAgents;
using Mawthooq.Domain.LocalAgents.ValueObjects;
using Mawthooq.Domain.Manufacturers;
using Mawthooq.Domain.Manufacturers.ValueObjects;
using Mawthooq.Domain.Products;
using Mawthooq.Domain.Products.Services;
using Mawthooq.Domain.Products.ValueObjects;

namespace Mawthooq.Application.Products.Commands.UseCases.CreateProduct
{
    public class CreateProductUseCase
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILocalAgentRepository _localAgentRepository;
        private readonly IManufacturerRepository _manufacturerRepository;
        private readonly ProductFactory _productFactory;

        public CreateProductUseCase(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IManufacturerRepository manufacturerRepository,
            ILocalAgentRepository localAgentRepository,
            ProductFactory productFactory)
        {
            ArgumentNullException.ThrowIfNull(productRepository, nameof(productRepository));
            ArgumentNullException.ThrowIfNull(categoryRepository, nameof(categoryRepository));
            ArgumentNullException.ThrowIfNull(manufacturerRepository, nameof(manufacturerRepository));
            ArgumentNullException.ThrowIfNull(localAgentRepository, nameof(localAgentRepository));
            ArgumentNullException.ThrowIfNull(productFactory, nameof(productFactory));

            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _localAgentRepository = localAgentRepository;
            _manufacturerRepository = manufacturerRepository;
            _productFactory = productFactory;
        }

        public async Task<CreateProductResponse> ExecuteAsync(
            CreateProductRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));

            CreateProductValidator.Validate(request);

            var info =
                request.ProductInformation;

            var (category, _) = await _categoryRepository.GetByIdAsync(
                CategoryId.From(info.CategoryId),
                cancellationToken);

            if (category == null)
                throw new CategoryNotFoundException(info.CategoryId);

            ManufacturerId manufacturerId = ManufacturerId.From(info.ManufacturerId);
            if (!await _manufacturerRepository.ExistsAndActiveAsync(manufacturerId, cancellationToken))
                throw new ManufacturerNotFoundException(info.ManufacturerId);

            LocalAgentId localAgentId = LocalAgentId.From(info.LocalAgentId);
            if (!await _localAgentRepository.ExistsAndActiveAsync(localAgentId, cancellationToken))
                throw new LocalAgentNotFoundException(info.LocalAgentId);

            SKU sKU = SKU.Create(info.Sku);

            if (await _productRepository.ExistsBySkuAsync(sKU, cancellationToken))
                throw new DuplicateSkuException(sKU.Value);

            if (request.UserBarcodes is not null && request.UserBarcodes.Count > 0)
            {

                foreach (var userBarcode in request.UserBarcodes)
                {
                    var barcodeDomain = userBarcode.Barcode.ToDomain();

                    if (await _productRepository.ExistsByBarcodeAsync(barcodeDomain, cancellationToken))
                    {
                        throw new DuplicateBarcodeException(userBarcode.Barcode.Value);
                    }
                }
            }

            var packaging =
                request.ToPackagingDomain();

            var image =
                info.Image.ToDomain();


            var product = await _productFactory
                .CreateAsync(
                    ProductId.New(),
                    info.TradeName,
                    sKU,
                    category.CategoryId,
                    manufacturerId,
                    localAgentId,
                    packaging,
                    image,
                    info.RequiresExpiryTracking!.Value,
                    info.CanBeReturnedIfOpened!.Value,
                    info.NearExpiryThresholdInDays,
                    cancellationToken);

            if (request.UserBarcodes is not null && request.UserBarcodes.Count > 0)
            {
                var firstVersionId = product.PackagingVersions.Single().PackagingVersionId;

                foreach (var userBarcode in request.UserBarcodes)
                {
                    product.AddCompanyBarcodeToVersion(
                        firstVersionId,
                        userBarcode.Unit,
                        userBarcode.Barcode.ToDomain());
                }
            }

            var (savedProduct, rowVersion) = await _productRepository.AddAsync(product, cancellationToken);

            if (savedProduct is null || rowVersion is null)
                throw new InvalidOperationException("Failed to create product.");

            return savedProduct.ToResponseCreate(rowVersion);
        }
    }
}
