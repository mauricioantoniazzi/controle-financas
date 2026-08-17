using System.Net;
using System.Text.Json;
using ControleFinancas.Domain.Exceptions;
using FluentValidation;

namespace ControleFinancas.Api.Middlewares;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro capturado pelo GlobalExceptionHandlerMiddleware: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        HttpStatusCode statusCode;
        object response;

        switch (exception)
        {
            case ValidationException validationEx:
                statusCode = HttpStatusCode.BadRequest;
                response = new
                {
                    status = (int)HttpStatusCode.BadRequest,
                    title = "Erro de validação",
                    errors = validationEx.Errors.Select(e => new { property = e.PropertyName, message = e.ErrorMessage })
                };
                break;

            case EntityNotFoundException notFoundEx:
                statusCode = HttpStatusCode.NotFound;
                response = new
                {
                    status = (int)HttpStatusCode.NotFound,
                    title = "Recurso não encontrado",
                    detail = notFoundEx.Message
                };
                break;

            case DomainException domainEx:
                statusCode = HttpStatusCode.BadRequest;
                response = new
                {
                    status = (int)HttpStatusCode.BadRequest,
                    title = "Regra de negócio violada",
                    detail = domainEx.Message
                };
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                response = new
                {
                    status = (int)HttpStatusCode.InternalServerError,
                    title = "Erro interno do servidor",
                    detail = "Ocorreu um erro inesperado. Por favor, tente novamente mais tarde."
                };
                break;
        }

        context.Response.StatusCode = (int)statusCode;
        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        return context.Response.WriteAsync(jsonResponse);
    }
}
