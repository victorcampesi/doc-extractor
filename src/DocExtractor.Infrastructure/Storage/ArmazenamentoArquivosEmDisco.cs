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

    public Stream Abrir(string caminho)
    {
        var nome = Path.GetFileName(caminho);
        return File.OpenRead(Path.Combine(diretorio, nome));
    }
}