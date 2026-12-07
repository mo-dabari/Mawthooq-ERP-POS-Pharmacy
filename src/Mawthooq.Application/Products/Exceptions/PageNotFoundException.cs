using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Common.Exceptions;

namespace Mawthooq.Application.Products.Exceptions
{
    public sealed class PageNotFoundException : NotFoundException
    {
        public PageNotFoundException(int pageNumber)
            : base($"Page {pageNumber} does not exist.")
        { }
    }
}
