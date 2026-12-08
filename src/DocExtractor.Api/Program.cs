using DocExtractor.Api.Endpoints;
using DocExtractor.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Connection string 'Default' não configurada. Veja o README.");

var diretorioArquivos = builder.Configuration["Armazenamento:Diretorio"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "storage");

builder.Services.AddInfrastructure(connectionString, diretorioArquivos);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapDocumentos();

app.Run();