using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace Mawthooq.Presentation.Shared.Errors
{
    public static class ErrorHandlingExtensions
    {
        public static IServiceCollection AddMawthooqErrorHandling(this IServiceCollection services)
        {
            ArgumentNullException.ThrowIfNull(services);

            services.AddProblemDetails();
            services.AddExceptionHandler<ApiExceptionHandler>();

            return services;
        }
    }
}
