using Observatorio.Domain.Dtos;
using Observatorio.Domain.Entities;

namespace Observatorio.Application.Interfaces;

public interface ILeiRepository
{
    Task<IReadOnlyList<LeiResumoDto>> ListarLeisAsync();
    Task<IReadOnlyList<CitacaoLeiDetalheDto>> ListarCitacoesAsync(int? leiId = null);
    Task<int> CriarLeiAsync(Lei lei);
    Task AtualizarVigenciaLeiAsync(int leiId, string situacaoVigencia, DateTime dataConferencia, int? publicacaoId);
    Task VincularCitacaoAsync(int paginaId, int leiId);
}
