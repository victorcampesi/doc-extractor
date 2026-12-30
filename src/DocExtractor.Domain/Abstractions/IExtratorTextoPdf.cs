namespace DocExtractor.Domain.Abstractions;

public interface IExtratorTextoPdf
{
    /// <summary>Extrai o texto de um PDF. Lança exceção se o PDF estiver corrompido.</summary>
    string Extrair(Stream pdf);
}