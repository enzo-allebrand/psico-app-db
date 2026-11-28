using Observatorio.Domain.Dtos;

namespace Observatorio.Application.Interfaces;

public interface IBuscaRepository
{
    Task<(IReadOnlyList<ResultadoBuscaDto> Resultados, long TempoMs)> BuscarPaginasFtsAsync(int usuarioId, string termo, string finalidade, int prazoGuardaDias, bool incluirNaoVigentes);
}
