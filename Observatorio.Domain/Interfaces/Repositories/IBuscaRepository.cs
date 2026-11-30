using Observatorio.Domain.DTO;

namespace Observatorio.Domain.Interfaces.Repositories;

public interface IBuscaRepository
{
    Task<(IReadOnlyList<ResultadoBuscaDto> Resultados, long TempoMs)> BuscarPaginasFtsAsync(int usuarioId, string termo, string finalidade, int prazoGuardaDias, bool incluirNaoVigentes);
}
