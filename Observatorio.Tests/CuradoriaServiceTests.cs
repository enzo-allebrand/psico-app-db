using Moq;
using Observatorio.Application.Interfaces;
using Observatorio.Application.Services;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Tests;

public class CuradoriaServiceTests
{
    private readonly Mock<ICuradoriaRepository> _curadoriaRepoMock;
    private readonly Mock<IAcervoRepository> _acervoRepoMock;
    private readonly CuradoriaService _service;

    public CuradoriaServiceTests()
    {
        _curadoriaRepoMock = new Mock<ICuradoriaRepository>();
        _acervoRepoMock = new Mock<IAcervoRepository>();
        _service = new CuradoriaService(_curadoriaRepoMock.Object, _acervoRepoMock.Object);
    }

    [Fact]
    public async Task CriarClassificacaoAsync_DeveEnviarCuradorIdNulo_QuandoOrigemForIA()
    {
        await _service.CriarClassificacaoAsync(1, 2, "IA", 3);

        _curadoriaRepoMock.Verify(r => r.CriarClassificacaoAsync(1, 2, "IA", null), Times.Once);
    }

    [Fact]
    public async Task CriarClassificacaoAsync_DeveEnviarCuradorIdPreenchido_QuandoOrigemForCurador()
    {
        await _service.CriarClassificacaoAsync(1, 2, "Curador", 3);

        _curadoriaRepoMock.Verify(r => r.CriarClassificacaoAsync(1, 2, "Curador", 3), Times.Once);
    }

    [Fact]
    public async Task CriarClassificacaoAsync_DeveLancarExcecao_QuandoOrigemInvalida()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.CriarClassificacaoAsync(1, 2, "Desconhecida", 3));
    }

    [Fact]
    public async Task HomologarClassificacaoAsync_DeveLancarExcecao_QuandoIdInvalido()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.HomologarClassificacaoAsync(0, 3));
    }

    [Fact]
    public async Task CriarEixoAsync_DeveLancarExcecao_QuandoNomeVazio()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.CriarEixoAsync("   "));
    }
}
