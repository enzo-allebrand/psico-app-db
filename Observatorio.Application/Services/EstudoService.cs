using Observatorio.Application.Interfaces;
using Observatorio.Domain.Dtos;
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

    public async Task<EstudoResumoDto> ObterResumoUsuarioAsync(int usuarioId)
    {
        var listas = await _estudoRepository.ListarMinhasListasAsync(usuarioId);
        var itens = await _estudoRepository.ListarItensDasMinhasListasAsync(usuarioId);
        var anotacoes = await _estudoRepository.ListarMinhasAnotacoesAsync(usuarioId);
        var consultas = await _estudoRepository.ListarMinhasConsultasAsync(usuarioId);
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

    public Task<IReadOnlyList<ListaLeitura>> ListarMinhasListasAsync(int usuarioId) => _estudoRepository.ListarMinhasListasAsync(usuarioId);

    public Task<int> CriarListaAsync(int usuarioId, string nomeLista)
    {
        if (string.IsNullOrWhiteSpace(nomeLista))
        {
            throw new RegraNegocioException("Informe o nome da lista de leitura.");
        }

        return _estudoRepository.CriarListaLeituraAsync(usuarioId, nomeLista.Trim());
    }

    public Task ExcluirListaAsync(int usuarioId, int listaId) => _estudoRepository.ExcluirListaLeituraAsync(usuarioId, listaId);

    public Task AdicionarItemListaAsync(int usuarioId, int listaId, int publicacaoId, int? paginaId)
    {
        if (listaId <= 0 || publicacaoId <= 0)
        {
            throw new RegraNegocioException("Selecione uma lista e uma publicação válidas.");
        }

        return _estudoRepository.AdicionarItemListaAsync(usuarioId, listaId, publicacaoId, paginaId);
    }

    public Task RemoverItemListaAsync(int usuarioId, int itemId) => _estudoRepository.RemoverItemListaAsync(usuarioId, itemId);

    public Task<int> CriarAnotacaoAsync(int usuarioId, int paginaId, string trecho)
    {
        if (paginaId <= 0)
        {
            throw new RegraNegocioException("Selecione a página para vincular a anotação.");
        }

        if (string.IsNullOrWhiteSpace(trecho))
        {
            throw new RegraNegocioException("Escreva o conteúdo da anotação.");
        }

        return _estudoRepository.CriarAnotacaoAsync(usuarioId, paginaId, trecho.Trim());
    }

    public Task ExcluirAnotacaoAsync(int usuarioId, int anotacaoId) => _estudoRepository.ExcluirAnotacaoAsync(usuarioId, anotacaoId);
}
