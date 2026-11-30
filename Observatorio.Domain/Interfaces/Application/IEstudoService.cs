using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Interfaces.Application;

public interface IEstudoService
{
    Task<EstudoResumoDto> ObterResumoUsuarioAsync(AuthData auth);
    Task<IReadOnlyList<ListaLeitura>> ListarMinhasListasAsync(AuthData auth);
    Task<int> CriarListaAsync(AuthData auth, string nomeLista);
    Task ExcluirListaAsync(AuthData auth, int listaId);
    Task AdicionarItemListaAsync(AuthData auth, int listaId, int publicacaoId, int? paginaId);
    Task RemoverItemListaAsync(AuthData auth, int itemId);
    Task<int> CriarAnotacaoAsync(AuthData auth, int paginaId, string trecho);
    Task ExcluirAnotacaoAsync(AuthData auth, int anotacaoId);
}
