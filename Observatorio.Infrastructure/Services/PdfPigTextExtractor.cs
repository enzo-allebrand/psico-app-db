using System.Text.RegularExpressions;
using Observatorio.Domain.Interfaces.Application;

using Observatorio.Domain.DTO;
using UglyToad.PdfPig;

namespace Observatorio.Infrastructure.Services;

public partial class PdfPigTextExtractor : IPdfTextExtractor
{
    public IReadOnlyList<PaginaExtraidaDto> ExtrairPaginas(byte[] pdfBytes)
    {
        var paginas = new List<PaginaExtraidaDto>();

        using var document = PdfDocument.Open(pdfBytes);
        foreach (var page in document.GetPages())
        {
            var textoBruto = page.Text ?? string.Empty;
            var textoLimpo = textoBruto.Replace("\0", string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(textoLimpo))
            {
                // Pagina sem texto extraivel (capa/imagem/em branco)
                continue;
            }

            int? numeroImpresso = TentarDetectarNumeroImpresso(textoLimpo, page.Number);

            paginas.Add(new PaginaExtraidaDto
            {
                NumeroArquivo = page.Number,
                NumeroImpresso = numeroImpresso,
                Texto = textoLimpo
            });
        }

        return paginas;
    }

    private static int? TentarDetectarNumeroImpresso(string texto, int numeroArquivo)
    {
        // Tenta identificar numeracao impressa isolada no inicio ou fim da pagina (ex.: cabecalho/rodape editorial)
        var linhas = texto
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (linhas.Length == 0)
        {
            return null;
        }

        string[] candidatas = [linhas[^1], linhas[0]];
        foreach (var linha in candidatas)
        {
            if (SomenteDigitosRegex().IsMatch(linha) && int.TryParse(linha, out var num))
            {
                if (num > 0 && Math.Abs(num - numeroArquivo) <= 15)
                {
                    return num;
                }
            }
        }

        return null;
    }

    [GeneratedRegex(@"^\d{1,4}$")]
    private static partial Regex SomenteDigitosRegex();
}
