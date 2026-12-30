using DocExtractor.Domain.Abstractions;
using DocExtractor.Domain.Enums;
using DocExtractor.Infrastructure.Persistence;
using Hangfire;
using Microsoft.EntityFrameworkCore;

namespace DocExtractor.Api.Jobs;

public class ProcessarDocumentoJob(
    AppDbContext db,
    IArmazenamentoArquivos armazenamento,
    IExtratorTextoPdf extrator,
    ILogger<ProcessarDocumentoJob> logger)
{
    [AutomaticRetry(Attempts = 3)]
    public async Task ExecutarAsync(Guid documentoId, CancellationToken ct)
    {
        var documento = await db.Documentos.FirstOrDefaultAsync(d => d.Id == documentoId, ct);

        if (documento is null)
        {
            logger.LogWarning("Documento {DocumentoId} não encontrado.", documentoId);
            return;
        }

        if (documento.Status is not (StatusDocumento.Recebido or StatusDocumento.Processando))
        {
            logger.LogInformation("Documento {DocumentoId} já está {Status}, nada a fazer.",
                documentoId, documento.Status);
            return;
        }

        if (documento.Status == StatusDocumento.Recebido)
        {
            documento.Status = StatusDocumento.Processando;
            documento.AtualizadoEm = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
        }

        string texto;
        try
        {
            await using var stream = armazenamento.Abrir(documento.CaminhoArquivo);
            texto = extrator.Extrair(stream);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Não foi possível ler o PDF do documento {DocumentoId}.", documentoId);
            await MarcarComoFalhouAsync(documento, ct);
            return;
        }

        if (string.IsNullOrWhiteSpace(texto))
        {
            logger.LogWarning("Documento {DocumentoId} não tem texto extraível.", documentoId);
            await MarcarComoFalhouAsync(documento, ct);
            return;
        }

        logger.LogInformation("Documento {DocumentoId}: texto extraído com {Caracteres} caracteres.",
            documentoId, texto.Trim().Length);
    }

    private async Task MarcarComoFalhouAsync(Domain.Entities.Documento documento, CancellationToken ct)
    {
        documento.Status = StatusDocumento.Falhou;
        documento.AtualizadoEm = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }
}