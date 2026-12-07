using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Queries.Common.Enums;
using Mawthooq.Application.Products.Queries.UseCases.GetProductDetails;
using Mawthooq.Application.Products.Queries.UseCases.GetProducts;
using Mawthooq.Application.Products.Queries.UseCases.ScanProductBarcode;
using Mawthooq.Application.Products.Queries.UseCases.SearchProducts;
using Mawthooq.Domain.Categories;
using Mawthooq.Domain.LocalAgents;
using Mawthooq.Domain.Manufacturers;
using Mawthooq.Domain.Products;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace Mawthooq.Api.Controller.Tests
{
    /// <summary>
    /// Starts the real API (real routing, JSON, validators, exception handler) inside the test process.
    /// Only the database-facing ports are replaced with mocks, so no SQL Server is needed.
    /// </summary>
    public sealed class ApiFactory : WebApplicationFactory<Program>
    {
        // read side
        public Mock<IScanProductBarcodeQueryRepository> ScanRepository { get; } = new();
        public Mock<IGetProductsQueryRepository> ListRepository { get; } = new();
        public Mock<IGetProductDetailsQueryRepository> DetailsRepository { get; } = new();
        public Mock<ISearchProductsQueryRepository> SearchRepository { get; } = new();

        // write side
        public Mock<IProductRepository> ProductRepository { get; } = new();
        public Mock<ICategoryRepository> CategoryRepository { get; } = new();
        public Mock<IManufacturerRepository> ManufacturerRepository { get; } = new();
        public Mock<ILocalAgentRepository> LocalAgentRepository { get; } = new();
        public Mock<IInternalBarcodeSequenceGenerator> SequenceGenerator { get; } = new();

        public ApiFactory()
        {
            ApplyDefaults();
        }

        // Program.cs reads builder.Configuration while the app is being built (AddInfrastructure(builder.Configuration)),
        // which happens BEFORE the factory's ConfigureAppConfiguration callbacks are applied.
        // Environment variables are read by WebApplication.CreateBuilder itself, so they are visible at that moment.
        static ApiFactory()
        {
            // "Testing" (not Development): the user-secrets with the real connection string are never loaded.
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Testing");

            // AddInfrastructure throws at startup when the connection string is missing (by design).
            // The connection is opened lazily, so this fake value is never used to connect.
            Environment.SetEnvironmentVariable(
                "ConnectionStrings__DefaultConnection",
                "Server=localhost;Database=Fake;User Id=fake;Password=fake;TrustServerCertificate=True");
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            // Runs after the application's own registrations, so these replace the SQL implementations.
            builder.ConfigureTestServices(services =>
            {
                Replace(services, ScanRepository.Object);
                Replace(services, ListRepository.Object);
                Replace(services, DetailsRepository.Object);
                Replace(services, SearchRepository.Object);   // removes all three search implementations

                Replace(services, ProductRepository.Object);
                Replace(services, CategoryRepository.Object);
                Replace(services, ManufacturerRepository.Object);
                Replace(services, LocalAgentRepository.Object);
                Replace(services, SequenceGenerator.Object);
            });
        }

        private static void Replace<T>(IServiceCollection services, T instance) where T : class
        {
            services.RemoveAll<T>();
            services.AddSingleton(instance);
        }

        /// <summary>The factory is shared by the tests of one class, so each test starts from clean mocks.</summary>
        public void ResetMocks()
        {
            ScanRepository.Reset();
            ListRepository.Reset();
            DetailsRepository.Reset();
            SearchRepository.Reset();
            ProductRepository.Reset();
            CategoryRepository.Reset();
            ManufacturerRepository.Reset();
            LocalAgentRepository.Reset();
            SequenceGenerator.Reset();

            ApplyDefaults();
        }

        // The search handler picks its repository by SearchBy, so the mock must always answer it.
        private void ApplyDefaults()
        {
            SearchRepository.SetupGet(r => r.SearchBy).Returns(ProductSearchBy.TradeName);
        }
    }
}
