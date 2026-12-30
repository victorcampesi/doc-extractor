using System.Text;
using DocExtractor.Domain.Abstractions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace DocExtractor.Infrastructure.Pdf;

public class ExtratorTextoPdf : IExtratorTextoPdf
{
    public string Extrair(Stream pdf)
    {
        using var documento = PdfDocument.Open(pdf);

        var texto = new StringBuilder();
        foreach (var pagina in documento.GetPages())
        {
            texto.AppendLine(ContentOrderTextExtractor.GetText(pagina));
        }

        return texto.ToString();
    }
}