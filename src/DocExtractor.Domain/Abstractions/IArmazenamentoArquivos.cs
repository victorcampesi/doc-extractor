namespace DocExtractor.Domain.Abstractions;

public interface IArmazenamentoArquivos
{
    Task<string> SalvarAsync(Stream conteudo, string extensao, CancellationToken ct = default);
}