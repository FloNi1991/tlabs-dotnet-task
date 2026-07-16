using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Reflection;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;


namespace TestApp.Server.ErrorHandling
{
    public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
        {
            var statusCode = exception switch
            {
                TestApp.ToDoList.Module.Exceptions.NotFoundException => StatusCodes.Status404NotFound,
                TestApp.ToDoList.Module.Exceptions.ValidationException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };
            
            logger.LogError(exception, "Request {Method} {Path} failed with status code {StatusCode}. TraceId: {TraceId}", httpContext.Request.Method, httpContext.Request.Path, statusCode, httpContext.TraceIdentifier);

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = GetTitle(statusCode),
                Detail = GetDetail(statusCode, exception),
                Instance = httpContext.Request.Path
            };
            
            problemDetails.Extensions["method"] = httpContext.Request.Method;
            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(problemDetails, ct);

            return true;
        }

        private static string GetTitle(int statusCode) => statusCode switch
        {
            StatusCodes.Status400BadRequest => "BadRequest",
            StatusCodes.Status404NotFound => "Not Found",
            _ => "Internal Server Error"
        };

        private static string GetDetail(int statusCode, Exception exception)
        {
            if (statusCode == StatusCodes.Status500InternalServerError)
                return "An unexpected error occurred.";

            return exception.Message;
        }
    }
}