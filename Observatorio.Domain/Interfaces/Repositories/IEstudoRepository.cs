using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Interfaces.Repositories;

public interface IEstudoRepository
{
    Task<IReadOnlyList<ListaLeitura>> ListarMinhasListasAsync(int usuarioId);
    Task<IReadOnlyList<ItemListaDetalheDto>> ListarItensDasMinhasListasAsync(int usuarioId);
    Task<int> CriarListaLeituraAsync(int usuarioId, string nomeLista);
    Task ExcluirListaLeituraAsync(int usuarioId, int listaId);
    Task AdicionarItemListaAsync(int usuarioId, int listaId, int publicacaoId, int? paginaId);
    Task RemoverItemListaAsync(int usuarioId, int itemId);
    Task<IReadOnlyList<AnotacaoDetalheDto>> ListarMinhasAnotacoesAsync(int usuarioId);
    Task<int> CriarAnotacaoAsync(int usuarioId, int paginaId, string trecho);
    Task ExcluirAnotacaoAsync(int usuarioId, int anotacaoId);
    Task<IReadOnlyList<MinhaConsultaDto>> ListarMinhasConsultasAsync(int usuarioId);
}
