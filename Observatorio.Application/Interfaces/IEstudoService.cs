using Observatorio.Domain.Dtos;
using Observatorio.Domain.Entities;

namespace Observatorio.Application.Interfaces;

public interface IEstudoService
{
    Task<EstudoResumoDto> ObterResumoUsuarioAsync(int usuarioId);
    Task<IReadOnlyList<ListaLeitura>> ListarMinhasListasAsync(int usuarioId);
    Task<int> CriarListaAsync(int usuarioId, string nomeLista);
    Task ExcluirListaAsync(int usuarioId, int listaId);
    Task AdicionarItemListaAsync(int usuarioId, int listaId, int publicacaoId, int? paginaId);
    Task RemoverItemListaAsync(int usuarioId, int itemId);
    Task<int> CriarAnotacaoAsync(int usuarioId, int paginaId, string trecho);
    Task ExcluirAnotacaoAsync(int usuarioId, int anotacaoId);
}
