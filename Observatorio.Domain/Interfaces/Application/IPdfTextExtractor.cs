using Observatorio.Domain.DTO;

namespace Observatorio.Domain.Interfaces.Application;

public interface IPdfTextExtractor
{
    IReadOnlyList<PaginaExtraidaDto> ExtrairPaginas(byte[] pdfBytes);
}
