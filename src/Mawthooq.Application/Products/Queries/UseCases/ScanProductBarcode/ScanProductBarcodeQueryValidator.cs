using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Common.Exceptions;
using Mawthooq.Application.Common.Validation;
using Mawthooq.Domain.Products.ValueObjects.Barcodes;

namespace Mawthooq.Application.Products.Queries.UseCases.ScanProductBarcode
{
    public static class ScanProductBarcodeQueryValidator
    {
        public static void Validate(ScanProductBarcodeQuery query)
        {
            List<string> errors = new();

            if (RequiredValidator.ValidateAndCollect(query.Barcode, nameof(query.Barcode), errors))
            {
                StringValidator.ValidateAndCollect(
                    query.Barcode,
                    nameof(query.Barcode),
                    Barcode.MaxValueLength,
                    errors);

                    RangeValidator.ValidateMin(query.Barcode.Length, 4 ,nameof(query.Barcode),errors);
            }


            if (errors.Count > 0) throw new ValidationException(errors);
        }
    }
}
