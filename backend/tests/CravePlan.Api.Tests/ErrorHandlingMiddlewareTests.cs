using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using CravePlan.Api.Middleware;
using CravePlan.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace CravePlan.Api.Tests;

public sealed class ErrorHandlingMiddlewareTests
{
    public static TheoryData<Exception, int, string> ExceptionCases => new()
    {
        { new ValidationException("invalid"), StatusCodes.Status400BadRequest, "errors.bad-request" },
        { new NotFoundException("missing"), StatusCodes.Status404NotFound, "errors.not-found" },
        { new ForbiddenException("forbidden"), StatusCodes.Status403Forbidden, "errors.forbidden" },
        { new ConflictException("conflict"), StatusCodes.Status409Conflict, "errors.conflict" },
        { new BusinessRuleViolationException("invalid"), StatusCodes.Status422UnprocessableEntity, "errors.business-rule-violation" },
        { new InvalidOperationException("boom"), StatusCodes.Status500InternalServerError, "errors.internal" },
    };

    [Theory]
    [MemberData(nameof(ExceptionCases))]
    public async Task InvokeAsync_MapsExceptionsToProblemDetails(Exception exception, int expectedStatusCode, string expectedType)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var middleware = new ErrorHandlingMiddleware(
            _ => Task.FromException(exception),
            NullLogger<ErrorHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);

        Assert.Equal(expectedStatusCode, context.Response.StatusCode);
        Assert.Equal(expectedType, document.RootElement.GetProperty("type").GetString());
    }
}