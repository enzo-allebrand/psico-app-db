using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Interfaces.Repositories;

public interface IAcervoRepository
{
    Task<DashboardResumoDto> ObterDashboardResumoAsync();
    Task<IReadOnlyList<PublicacaoResumoDto>> ListarPublicacoesAsync(int? categoriaId = null, bool apenasSemCategoria = false, string? filtroTitulo = null);
    Task<PublicacaoResumoDto?> ObterPublicacaoResumoAsync(int publicacaoId);
    Task<int?> ObterVersaoVigenteFuncaoAsync(int publicacaoId);
    Task<IReadOnlyList<VersaoResumoDto>> ListarVersoesAsync(int publicacaoId);
    Task<IReadOnlyList<Pagina>> ListarPaginasVersaoAsync(int versaoId, int limite = 50);
    Task<IReadOnlyList<PaginaSelecaoDto>> ListarPaginasParaSelecaoAsync(int limite = 60);
    Task<IReadOnlyList<VinculoEdicaoDto>> ListarVinculosEdicaoAsync(int? publicacaoId = null);
    Task<IReadOnlyList<Fonte>> ListarFontesAsync();
    Task<IReadOnlyList<Obra>> ListarObrasAsync();
    Task<IReadOnlyList<Categoria>> ListarCategoriasAsync();
    Task<IReadOnlyList<int>> ListarCategoriasIdsDaPublicacaoAsync(int publicacaoId);
    Task<int> CriarFonteAsync(Fonte fonte);
    Task<int> CriarObraAsync(Obra obra);
    Task<int> CriarCategoriaAsync(Categoria categoria);
    Task<int> CriarPublicacaoAsync(Publicacao publicacao, IEnumerable<int> categoriaIds);
    Task AtualizarCategoriasPublicacaoAsync(int publicacaoId, IEnumerable<int> categoriaIds);
    Task CriarVinculoEdicaoAsync(int publicacaoAntigaId, int publicacaoRecenteId, bool maisRecente);
    Task<int> RegistrarNovaVersaoProcedureAsync(int publicacaoId, DateTime dataPublicacao, byte[]? arquivo, DateTime dataConferencia);
    Task AtualizarArquivoVersaoAsync(int versaoId, byte[] arquivo, DateTime dataConferencia);
    Task<int> IndexarPaginasLoteAsync(int versaoId, IReadOnlyList<PaginaExtraidaDto> paginas);
    Task TentarExcluirVersaoAsync(int versaoId);
    Task<int> AdicionarPaginaAsync(Pagina pagina);
    Task<ArquivoDownloadDto?> ObterArquivoVersaoAsync(int versaoId);
}
