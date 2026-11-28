using Observatorio.Domain.Dtos;

namespace Observatorio.Application.Interfaces;

public interface IPdfTextExtractor
{
    IReadOnlyList<PaginaExtraidaDto> ExtrairPaginas(byte[] pdfBytes);
}
