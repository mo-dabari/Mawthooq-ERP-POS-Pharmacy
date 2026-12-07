using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Common.Exceptions;

namespace Mawthooq.Presentation.Shared.Common
{
    public static class RouteIds
    {
        public static void EnsureMatches(Guid routeId, Guid? bodyId, string propertyName)
        {
            if (bodyId is null)
                return;

            if (bodyId.Value != routeId)
                throw new ValidationException(
                    [$"{propertyName} in the body must match the id in the route."]);
        }
    }
}
