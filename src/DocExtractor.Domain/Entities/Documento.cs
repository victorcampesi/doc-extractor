using DocExtractor.Domain.Enums;

namespace DocExtractor.Domain.Entities;

public class Documento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string NomeArquivo { get; set; } = string.Empty;
    public string CaminhoArquivo { get; set; } = string.Empty;
    public StatusDocumento Status { get; set; } = StatusDocumento.Recebido;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

    public List<Extracao> Extracoes { get; set; } = [];
}