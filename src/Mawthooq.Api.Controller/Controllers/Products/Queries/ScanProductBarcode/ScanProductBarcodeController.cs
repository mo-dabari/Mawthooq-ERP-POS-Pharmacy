using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Products.Queries.UseCases.ScanProductBarcode;
using Microsoft.AspNetCore.Mvc;

namespace Mawthooq.Api.Controller.Controllers.Products.Queries.ScanProductBarcode
{
    [ApiController]
    [Route("api/products")]
    public class ScanProductBarcodeController : ControllerBase
    {
        private readonly ScanProductBarcodeHandler _scanProductBarcodeHandler;

        public ScanProductBarcodeController(ScanProductBarcodeHandler scanProductBarcodeHandler)
        {
            ArgumentNullException.ThrowIfNull(scanProductBarcodeHandler, nameof(scanProductBarcodeHandler));
            _scanProductBarcodeHandler = scanProductBarcodeHandler;
        }

        [HttpGet("scan")]
        public async Task<ActionResult<ScanProductBarcodeDto>> Scan([FromQuery] string? barcode, CancellationToken cancellationToken)
        {

            var query = new ScanProductBarcodeQuery(barcode!);

            var result = await _scanProductBarcodeHandler.HandleAsync(query, cancellationToken);

            return result is null ? NotFound() : Ok(result);
        }
    }
}
