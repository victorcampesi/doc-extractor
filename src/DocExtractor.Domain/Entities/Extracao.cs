namespace DocExtractor.Domain.Entities;

public class Extracao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DocumentoId { get; set; }
    public Documento Documento { get; set; } = null!;

    public string JsonBruto { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int TokensEntrada { get; set; }
    public int TokensSaida { get; set; }
    public long LatenciaMs { get; set; }
    public decimal CustoEstimado { get; set; }
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
}