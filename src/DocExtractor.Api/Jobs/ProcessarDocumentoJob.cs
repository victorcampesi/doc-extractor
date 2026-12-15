using DocExtractor.Domain.Enums;
using DocExtractor.Infrastructure.Persistence;
using Hangfire;
using Microsoft.EntityFrameworkCore;

namespace DocExtractor.Api.Jobs;

public class ProcessarDocumentoJob(AppDbContext db, ILogger<ProcessarDocumentoJob> logger)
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

        if (documento.Status != StatusDocumento.Recebido)
        {
            logger.LogInformation("Documento {DocumentoId} já está {Status}, nada a fazer.",
                documentoId, documento.Status);
            return;
        }

        documento.Status = StatusDocumento.Processando;
        documento.AtualizadoEm = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Documento {DocumentoId} em processamento.", documentoId);
    }
}