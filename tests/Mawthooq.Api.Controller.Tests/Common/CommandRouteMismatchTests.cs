using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;

namespace Mawthooq.Api.Controller.Tests.Common
{
    /// <summary>
    /// One row per command endpoint. Each request carries a productId in the body that differs from the route.
    /// Expected: 400 with the message written by RouteIds, and the database is never touched.
    /// A wrong verb or a wrong URL fails here too (404 or 405 instead of 400).
    /// </summary>
    public class CommandRouteMismatchTests : IClassFixture<ApiFactory>
    {
        private const string RowVersion = "AAAAAAAACCE=";
        private const string Image = """{"storageKey":"k","fileName":"f.png","mimeType":"image/png"}""";
        private const string Barcode = """{"value":"6221234567890","type":"EAN13"}""";

        private readonly ApiFactory _factory;
        private readonly HttpClient _client;

        public CommandRouteMismatchTests(ApiFactory factory)
        {
            _factory = factory;
            _factory.ResetMocks();
            _client = factory.CreateClient();
        }

        public static IEnumerable<object[]> Endpoints() => new[]
        {
        new object[] { "PUT",  "",                                      "UpdateProductInformation",    $$"""{"productId":"{0}","tradeName":"Panadol","categoryId":"{1}","image":{{Image}},"canBeReturnedIfOpened":true,"nearExpiryThresholdInDays":90,"rowVersion":"{{RowVersion}}"}""" },
        new object[] { "PUT",  "/category",                             "ChangeProductCategory",       $$"""{"productId":"{0}","categoryId":"{1}","rowVersion":"{{RowVersion}}"}""" },
        new object[] { "PUT",  "/near-expiry-threshold",                "ChangeNearExpiryThreshold",   $$"""{"productId":"{0}","nearExpiryThresholdInDays":90,"rowVersion":"{{RowVersion}}"}""" },
        new object[] { "PUT",  "/activate",                             "ActivateProduct",             $$"""{"productId":"{0}","rowVersion":"{{RowVersion}}"}""" },
        new object[] { "PUT",  "/deactivate",                           "DiscontinueProduct",          $$"""{"productId":"{0}","rowVersion":"{{RowVersion}}"}""" },
        new object[] { "PUT",  "/allow-return-if-opened",               "AllowReturnIfOpened",         $$"""{"productId":"{0}","rowVersion":"{{RowVersion}}"}""" },
        new object[] { "PUT",  "/disallow-return-if-opened",            "DisallowReturnIfOpened",      $$"""{"productId":"{0}","rowVersion":"{{RowVersion}}"}""" },
        new object[] { "POST", "/packaging-versions",                   "AddPackagingVersion",         $$"""{"productId":"{0}","template":"SingleUnit","packaging":{"smallUnit":"Bottle"},"rowVersion":"{{RowVersion}}"}""" },
        new object[] { "PUT",  "/packaging-versions/activate",          "ActivatePackagingVersion",    $$"""{"productId":"{0}","packagingVersionId":"{1}","rowVersion":"{{RowVersion}}"}""" },
        new object[] { "PUT",  "/packaging-versions/deactivate",        "DeactivatePackagingVersion",  $$"""{"productId":"{0}","packagingVersionId":"{1}","rowVersion":"{{RowVersion}}"}""" },
        new object[] { "POST", "/packaging-versions/units/barcodes",        "AddingNewBarcodeToUnit",      $$"""{"productId":"{0}","packagingVersionId":"{1}","unit":"Box","barcode":{{Barcode}},"rowVersion":"{{RowVersion}}"}""" },
        new object[] { "POST", "/packaging-versions/units/barcodes/remove", "RemoveCompanyBarcodeToUnit", $$"""{"productId":"{0}","packagingVersionId":"{1}","unit":"Box","barcode":{{Barcode}},"rowVersion":"{{RowVersion}}"}""" },
    };

        [Theory]
        [MemberData(nameof(Endpoints))]
        public async Task Should_Return400AndTouchNothing_When_BodyProductIdDiffersFromRoute(
            string method, string suffix, string name, string bodyTemplate)
        {
            var routeId = Guid.NewGuid();
            var bodyId = Guid.NewGuid();
            var body = bodyTemplate
                .Replace("{0}", bodyId.ToString())
                .Replace("{1}", Guid.NewGuid().ToString());

            var request = new HttpRequestMessage(new HttpMethod(method), $"/api/products/{routeId}{suffix}")
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };

            var response = await _client.SendAsync(request);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, because: name);

            // The message comes from RouteIds (our ValidationException shape), not from the framework's model validation.
            var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
            problem.GetProperty("errors")[0].GetString().Should().Contain("must match the id in the route");

            _factory.ProductRepository.Invocations.Should().BeEmpty(because: name);
        }
    }
}
