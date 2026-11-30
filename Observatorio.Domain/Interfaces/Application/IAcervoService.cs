using Observatorio.Domain.DTO;

namespace Observatorio.Domain.Interfaces.Application;

public interface IAcervoService
{
    Task<DashboardPaginaDto> ObterDashboardAsync();
    Task<AcervoCatalogoDto> ObterCatalogoAsync(int? categoriaId = null, bool apenasSemCategoria = false, string? filtroTitulo = null);
    Task<PublicacaoDetalheCompletoDto?> ObterDetalhePublicacaoAsync(int publicacaoId, int? versaoId = null);
    Task<CriarPublicacaoResultadoDto> CriarPublicacaoAsync(string titulo, string tipo, string endereco, DateTime? dataSite, DateTime? dataObra, int fonteId, int? obraId, IEnumerable<int>? categoriaIds, byte[]? pdfBytes, string? pdfNomeArquivo, bool extrairPaginas);
    Task<int> CriarFonteAsync(string nome, string tipo, string endereco);
    Task<int> CriarCategoriaAsync(string nome, string? descricao);
    Task CriarVinculoEdicaoAsync(int publicacaoAntigaId, int publicacaoRecenteId);
    Task AtualizarCategoriasPublicacaoAsync(int publicacaoId, IEnumerable<int>? categoriaIds);
    Task<UploadPdfResultadoDto> RegistrarNovaVersaoAsync(int publicacaoId, DateTime dataPublicacao, DateTime dataConferencia, byte[]? pdfBytes, string? pdfNomeArquivo, bool extrairPaginas);
    Task<UploadPdfResultadoDto> AnexarPdfVersaoAsync(int versaoId, DateTime dataConferencia, byte[]? pdfBytes, string? pdfNomeArquivo, bool extrairPaginas);
    Task TentarExcluirVersaoAsync(int versaoId);
    Task<int> AdicionarPaginaAsync(int versaoId, int numeroArquivo, int? numeroImpresso, string texto);
    Task<ArquivoDownloadDto?> ObterPdfValidoParaEntregaAsync(int versaoId);
}
