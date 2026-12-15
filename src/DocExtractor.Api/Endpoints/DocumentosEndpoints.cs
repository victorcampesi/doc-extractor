using DocExtractor.Api.Jobs;
using DocExtractor.Domain.Abstractions;
using DocExtractor.Domain.Entities;
using DocExtractor.Infrastructure.Persistence;
using Hangfire;
using Microsoft.EntityFrameworkCore;

namespace DocExtractor.Api.Endpoints;

public record DocumentoResponse(Guid Id, string NomeArquivo, string Status, DateTime CriadoEm);

public static class DocumentosEndpoints
{
    private const long TamanhoMaximoBytes = 10 * 1024 * 1024; // 10 MB

    public static IEndpointRouteBuilder MapDocumentos(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/documentos");

        grupo.MapPost("/", async (
            IFormFile arquivo,
            AppDbContext db,
            IArmazenamentoArquivos armazenamento,
            IBackgroundJobClient jobs,
            CancellationToken ct) =>
        {
            if (arquivo.Length == 0)
                return Results.BadRequest(new { erro = "O arquivo está vazio." });

            if (arquivo.Length > TamanhoMaximoBytes)
                return Results.BadRequest(new { erro = "O arquivo excede 10 MB." });

            if (!string.Equals(Path.GetExtension(arquivo.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
                return Results.BadRequest(new { erro = "Envie um arquivo .pdf." });

            await using var stream = arquivo.OpenReadStream();

            // Confere o conteúdo, não só a extensão: todo PDF começa com "%PDF-".
            var cabecalho = new byte[5];
            await stream.ReadAtLeastAsync(cabecalho, 5, throwOnEndOfStream: false, ct);
            if (!cabecalho.AsSpan().SequenceEqual("%PDF-"u8))
                return Results.BadRequest(new { erro = "O arquivo não é um PDF válido." });
            stream.Seek(0, SeekOrigin.Begin);

            var caminho = await armazenamento.SalvarAsync(stream, ".pdf", ct);

            var nome = Path.GetFileName(arquivo.FileName);
            var documento = new Documento
            {
                NomeArquivo = nome[..Math.Min(nome.Length, 255)],
                CaminhoArquivo = caminho
            };

            db.Documentos.Add(documento);
            await db.SaveChangesAsync(ct);

            jobs.Enqueue<ProcessarDocumentoJob>(j => j.ExecutarAsync(documento.Id, CancellationToken.None));

            return Results.Created($"/documentos/{documento.Id}", ParaResponse(documento));
        })
        .DisableAntiforgery();

        grupo.MapGet("/{id:guid}", async (Guid id, AppDbContext db, CancellationToken ct) =>
        {
            var documento = await db.Documentos.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);
            return documento is null ? Results.NotFound() : Results.Ok(ParaResponse(documento));
        });

        return app;
    }

    private static DocumentoResponse ParaResponse(Documento d) =>
        new(d.Id, d.NomeArquivo, d.Status.ToString(), d.CriadoEm);
}