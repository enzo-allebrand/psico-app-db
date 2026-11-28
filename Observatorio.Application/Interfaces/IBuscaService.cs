using Observatorio.Domain.Dtos;

namespace Observatorio.Application.Interfaces;

public interface IBuscaService
{
    Task<BuscaRespostaDto> PesquisarAsync(int usuarioId, string termo, string finalidade, int prazoGuardaDias, bool incluirNaoVigentes);
}
