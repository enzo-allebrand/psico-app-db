using Observatorio.Application.Services;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Enums;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Repositories;

namespace Observatorio.Tests;

public class EstudoServiceTests
{
    private static readonly AuthData Usuario = new(5, TipoUsuario.Estudante);

    private readonly IEstudoRepository _estudoRepository;
    private readonly IAcervoRepository _acervoRepository;
    private readonly EstudoService _service;

    public EstudoServiceTests()
    {
        _estudoRepository = Substitute.For<IEstudoRepository>();
        _acervoRepository = Substitute.For<IAcervoRepository>();
        _service = new EstudoService(_estudoRepository, _acervoRepository);
    }

    [Fact]
    public async Task CriarListaAsync_DeveLancarExcecao_QuandoNomeVazio()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.CriarListaAsync(Usuario, "  "));
    }

    [Fact]
    public async Task CriarAnotacaoAsync_DeveLancarExcecao_QuandoTrechoVazioOuPaginaInvalida()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.CriarAnotacaoAsync(Usuario, 0, "Trecho válido"));
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.CriarAnotacaoAsync(Usuario, 2, "   "));
    }

    [Fact]
    public async Task AdicionarItemListaAsync_DeveLancarExcecao_QuandoIdsInvalidos()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.AdicionarItemListaAsync(Usuario, 0, 1, 2));
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.AdicionarItemListaAsync(Usuario, 1, 0, 2));
    }

    [Fact]
    public async Task ObterResumoUsuarioAsync_DeveAgregarTodosOsDadosDoUsuario()
    {
        _estudoRepository.ListarMinhasListasAsync(5).Returns([new ListaLeitura { Id = 1, NomeLista = "Ética" }]);
        _estudoRepository.ListarItensDasMinhasListasAsync(5).Returns([]);
        _estudoRepository.ListarMinhasAnotacoesAsync(5).Returns([new AnotacaoDetalheDto { Id = 1, Trecho = "Nota" }]);
        _estudoRepository.ListarMinhasConsultasAsync(5).Returns([]);
        _acervoRepository.ListarPaginasParaSelecaoAsync(60).Returns([new PaginaSelecaoDto { PaginaId = 2 }]);

        var resumo = await _service.ObterResumoUsuarioAsync(Usuario);

        Assert.Single(resumo.MinhasListas);
        Assert.Single(resumo.MinhasAnotacoes);
        Assert.Single(resumo.PaginasDisponiveis);
    }

    [Fact]
    public async Task OperacoesDoUsuario_DevemUsarIdDoAuthData()
    {
        await _service.ExcluirListaAsync(Usuario, 10);
        await _service.RemoverItemListaAsync(Usuario, 11);
        await _service.ExcluirAnotacaoAsync(Usuario, 12);
        await _service.CriarListaAsync(Usuario, " Ética ");

        await _estudoRepository.Received(1).ExcluirListaLeituraAsync(5, 10);
        await _estudoRepository.Received(1).RemoverItemListaAsync(5, 11);
        await _estudoRepository.Received(1).ExcluirAnotacaoAsync(5, 12);
        await _estudoRepository.Received(1).CriarListaLeituraAsync(5, "Ética");
    }
}
