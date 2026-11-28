using Moq;
using Observatorio.Application.Interfaces;
using Observatorio.Application.Services;
using Observatorio.Domain.Dtos;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Tests;

public class EstudoServiceTests
{
    private readonly Mock<IEstudoRepository> _estudoRepoMock;
    private readonly Mock<IAcervoRepository> _acervoRepoMock;
    private readonly EstudoService _service;

    public EstudoServiceTests()
    {
        _estudoRepoMock = new Mock<IEstudoRepository>();
        _acervoRepoMock = new Mock<IAcervoRepository>();
        _service = new EstudoService(_estudoRepoMock.Object, _acervoRepoMock.Object);
    }

    [Fact]
    public async Task CriarListaAsync_DeveLancarExcecao_QuandoNomeVazio()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.CriarListaAsync(5, "  "));
    }

    [Fact]
    public async Task CriarAnotacaoAsync_DeveLancarExcecao_QuandoTrechoVazioOuPaginaInvalida()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.CriarAnotacaoAsync(5, 0, "Trecho válido"));
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.CriarAnotacaoAsync(5, 2, "   "));
    }

    [Fact]
    public async Task AdicionarItemListaAsync_DeveLancarExcecao_QuandoIdsInvalidos()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.AdicionarItemListaAsync(5, 0, 1, 2));
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.AdicionarItemListaAsync(5, 1, 0, 2));
    }

    [Fact]
    public async Task ObterResumoUsuarioAsync_DeveAgregarTodosOsDadosDoUsuario()
    {
        _estudoRepoMock.Setup(r => r.ListarMinhasListasAsync(5)).ReturnsAsync([new ListaLeitura { Id = 1, NomeLista = "Ética" }]);
        _estudoRepoMock.Setup(r => r.ListarItensDasMinhasListasAsync(5)).ReturnsAsync([]);
        _estudoRepoMock.Setup(r => r.ListarMinhasAnotacoesAsync(5)).ReturnsAsync([new AnotacaoDetalheDto { Id = 1, Trecho = "Nota" }]);
        _estudoRepoMock.Setup(r => r.ListarMinhasConsultasAsync(5)).ReturnsAsync([]);
        _acervoRepoMock.Setup(r => r.ListarPaginasParaSelecaoAsync(60)).ReturnsAsync([new PaginaSelecaoDto { PaginaId = 2 }]);

        var resumo = await _service.ObterResumoUsuarioAsync(5);

        Assert.Single(resumo.MinhasListas);
        Assert.Single(resumo.MinhasAnotacoes);
        Assert.Single(resumo.PaginasDisponiveis);
    }
}
