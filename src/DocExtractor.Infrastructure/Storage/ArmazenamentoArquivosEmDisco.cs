using DocExtractor.Domain.Abstractions;

namespace DocExtractor.Infrastructure.Storage;

public class ArmazenamentoArquivosEmDisco(string diretorio) : IArmazenamentoArquivos
{
    public async Task<string> SalvarAsync(Stream conteudo, string extensao, CancellationToken ct = default)
    {
        Directory.CreateDirectory(diretorio);

        var nome = $"{Guid.NewGuid():N}{extensao}";
        var caminho = Path.Combine(diretorio, nome);

        await using var destino = File.Create(caminho);
        await conteudo.CopyToAsync(destino, ct);

        return nome;
    }
}