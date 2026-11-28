using Moq;
using Observatorio.Application.Interfaces;
using Observatorio.Application.Services;
using Observatorio.Domain.Dtos;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Tests;

public class BuscaServiceTests
{
    private readonly Mock<IBuscaRepository> _buscaRepositoryMock;
    private readonly BuscaService _service;

    public BuscaServiceTests()
    {
        _buscaRepositoryMock = new Mock<IBuscaRepository>();
        _service = new BuscaService(_buscaRepositoryMock.Object);
    }

    [Theory]
    [InlineData("", "Relatório", 30)]
    [InlineData("sigilo", "", 30)]
    [InlineData("sigilo", "Relatório", 0)]
    [InlineData("sigilo", "Relatório", 366)]
    public async Task PesquisarAsync_DeveLancarExcecao_QuandoParametrosForaDasRegras(string termo, string finalidade, int prazo)
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.PesquisarAsync(1, termo, finalidade, prazo, false));

        _buscaRepositoryMock.Verify(
            r => r.BuscarPaginasFtsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public async Task PesquisarAsync_DeveChamarRepositorioComTrimERetornarResultados()
    {
        IReadOnlyList<ResultadoBuscaDto> encontrados =
        [
            new ResultadoBuscaDto { PaginaId = 2, Titulo = "CRAS/SUAS", NumeroArquivo = 152, NumeroImpresso = 148 }
        ];

        _buscaRepositoryMock
            .Setup(r => r.BuscarPaginasFtsAsync(1, "sigilo", "Relatório CRAS", 30, false))
            .ReturnsAsync((encontrados, 14L));

        var resposta = await _service.PesquisarAsync(1, "  sigilo ", " Relatório CRAS ", 30, false);

        Assert.Equal("sigilo", resposta.Termo);
        Assert.Equal(14L, resposta.TempoMs);
        Assert.Single(resposta.Resultados);
    }
}
