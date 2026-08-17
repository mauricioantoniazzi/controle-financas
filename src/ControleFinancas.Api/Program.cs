using System.Text.Json.Serialization;
using ControleFinancas.Api.Middlewares;
using ControleFinancas.Application;
using ControleFinancas.Infrastructure;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuração das camadas Clean Architecture
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// Controllers com conversão amigável de Enums em JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// Configuração do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Controle de Finanças API",
        Version = "v1",
        Description = "API de Controle Financeiro Pessoal desenvolvida com .NET 8, DDD, CQRS (MediatR), EF Core, Dapper e PostgreSQL."
    });
});

var app = builder.Build();

// Middleware Global de Tratamento de Exceções
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Controle de Finanças v1");
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
