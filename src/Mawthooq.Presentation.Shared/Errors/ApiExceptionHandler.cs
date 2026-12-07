using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Mawthooq.Application.Common.Exceptions;
using Mawthooq.Domain.SharedKernel.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AppValidationException = Mawthooq.Application.Common.Exceptions.ValidationException;


namespace Mawthooq.Presentation.Shared.Errors;

/// <summary>
/// Translates the exceptions that the Application and the Domain throw into HTTP responses
/// (RFC 9457 ProblemDetails). Anything not listed here is not handled (returns false) and stays a 500.
/// </summary>
public sealed class ApiExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public ApiExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        ArgumentNullException.ThrowIfNull(problemDetailsService);
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = Map(exception);
        if (problem is null)
            return false;

        httpContext.Response.StatusCode = problem.Status!.Value;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }

    private static ProblemDetails? Map(Exception exception) => exception switch
    {
       AppValidationException v => Create(
            StatusCodes.Status400BadRequest,
            "Validation failed",
            "One or more validation errors occurred.",
            v.Errors),
        NotFoundException e => Create(StatusCodes.Status404NotFound, "Not found", e.Message),
        ConflictException e => Create(StatusCodes.Status409Conflict, "Conflict", e.Message),
        DomainRuleViolationException e => Create(StatusCodes.Status422UnprocessableEntity, "Business rule violation", e.Message),
        ArgumentException e => Create(StatusCodes.Status400BadRequest, "Invalid value", e.Message),
        NotSupportedException e => Create(StatusCodes.Status400BadRequest, "Not supported", e.Message),
        _ => null
    };

    private static ProblemDetails Create(int status, string title, string detail, IReadOnlyList<string>? errors = null)
    {
        var problem = new ProblemDetails { Status = status, Title = title, Detail = detail };

        if (errors is not null)
            problem.Extensions["errors"] = errors;

        return problem;
    }
}
