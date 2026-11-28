using Moq;
using Observatorio.Application.Interfaces;
using Observatorio.Application.Services;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Tests;

public class LeiServiceTests
{
    private readonly Mock<ILeiRepository> _leiRepoMock;
    private readonly Mock<IAcervoRepository> _acervoRepoMock;
    private readonly LeiService _service;

    public LeiServiceTests()
    {
        _leiRepoMock = new Mock<ILeiRepository>();
        _acervoRepoMock = new Mock<IAcervoRepository>();
        _service = new LeiService(_leiRepoMock.Object, _acervoRepoMock.Object);
    }

    [Fact]
    public async Task CriarLeiAsync_DeveLancarExcecao_QuandoSituacaoVigenciaInvalida()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.CriarLeiAsync("10.216/2001", DateTime.Today, "Ementa", "StatusInvalido", DateTime.Today, 2, null));
    }

    [Fact]
    public async Task CriarLeiAsync_DeveLancarExcecao_QuandoNumeroOuEmentaVazios()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.CriarLeiAsync("", DateTime.Today, "Ementa", "Em vigor", DateTime.Today, 2, null));

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.CriarLeiAsync("10.216/2001", DateTime.Today, "", "Em vigor", DateTime.Today, 2, null));
    }

    [Fact]
    public async Task CriarLeiAsync_DeveDelegarParaRepositorio_QuandoDadosValidos()
    {
        _leiRepoMock.Setup(r => r.CriarLeiAsync(It.IsAny<Lei>())).ReturnsAsync(7);

        var id = await _service.CriarLeiAsync(
            " 8.069/1990 ",
            new DateTime(1990, 7, 13),
            " Estatuto da Criança e do Adolescente ",
            "Em vigor",
            DateTime.Today,
            2,
            null);

        Assert.Equal(7, id);
        _leiRepoMock.Verify(r => r.CriarLeiAsync(It.Is<Lei>(l =>
            l.Numero == "8.069/1990" &&
            l.Ementa == "Estatuto da Criança e do Adolescente" &&
            l.SituacaoVigencia == "Em vigor")), Times.Once);
    }

    [Fact]
    public async Task AtualizarVigenciaAsync_DeveLancarExcecao_QuandoSituacaoInvalida()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.AtualizarVigenciaAsync(1, "Suspensa", DateTime.Today, null));
    }
}
