using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Application.Services;

public class EstudoService : IEstudoService
{
    private readonly IEstudoRepository _estudoRepository;
    private readonly IAcervoRepository _acervoRepository;

    public EstudoService(IEstudoRepository estudoRepository, IAcervoRepository acervoRepository)
    {
        _estudoRepository = estudoRepository;
        _acervoRepository = acervoRepository;
    }

    public async Task<EstudoResumoDto> ObterResumoUsuarioAsync(AuthData auth)
    {
        var listas = await _estudoRepository.ListarMinhasListasAsync(auth.IdUsuario);
        var itens = await _estudoRepository.ListarItensDasMinhasListasAsync(auth.IdUsuario);
        var anotacoes = await _estudoRepository.ListarMinhasAnotacoesAsync(auth.IdUsuario);
        var consultas = await _estudoRepository.ListarMinhasConsultasAsync(auth.IdUsuario);
        var paginas = await _acervoRepository.ListarPaginasParaSelecaoAsync(60);

        return new EstudoResumoDto
        {
            MinhasListas = listas,
            ItensListas = itens,
            MinhasAnotacoes = anotacoes,
            MinhasConsultas = consultas,
            PaginasDisponiveis = paginas
        };
    }

    public Task<IReadOnlyList<ListaLeitura>> ListarMinhasListasAsync(AuthData auth) => _estudoRepository.ListarMinhasListasAsync(auth.IdUsuario);

    public Task<int> CriarListaAsync(AuthData auth, string nomeLista)
    {
        if (string.IsNullOrWhiteSpace(nomeLista))
        {
            throw new RegraNegocioException("Informe o nome da lista de leitura.");
        }

        return _estudoRepository.CriarListaLeituraAsync(auth.IdUsuario, nomeLista.Trim());
    }

    public Task ExcluirListaAsync(AuthData auth, int listaId) => _estudoRepository.ExcluirListaLeituraAsync(auth.IdUsuario, listaId);

    public Task AdicionarItemListaAsync(AuthData auth, int listaId, int publicacaoId, int? paginaId)
    {
        if (listaId <= 0 || publicacaoId <= 0)
        {
            throw new RegraNegocioException("Selecione uma lista e uma publicação válidas.");
        }

        return _estudoRepository.AdicionarItemListaAsync(auth.IdUsuario, listaId, publicacaoId, paginaId);
    }

    public Task RemoverItemListaAsync(AuthData auth, int itemId) => _estudoRepository.RemoverItemListaAsync(auth.IdUsuario, itemId);

    public Task<int> CriarAnotacaoAsync(AuthData auth, int paginaId, string trecho)
    {
        if (paginaId <= 0)
        {
            throw new RegraNegocioException("Selecione a página para vincular a anotação.");
        }

        if (string.IsNullOrWhiteSpace(trecho))
        {
            throw new RegraNegocioException("Escreva o conteúdo da anotação.");
        }

        return _estudoRepository.CriarAnotacaoAsync(auth.IdUsuario, paginaId, trecho.Trim());
    }

    public Task ExcluirAnotacaoAsync(AuthData auth, int anotacaoId) => _estudoRepository.ExcluirAnotacaoAsync(auth.IdUsuario, anotacaoId);
}
