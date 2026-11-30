using Observatorio.Application.Services;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Enums;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Repositories;

namespace Observatorio.Tests;

public class BuscaServiceTests
{
    private static readonly AuthData Profissional = new(1, TipoUsuario.Profissional);

    private readonly IBuscaRepository _buscaRepository;
    private readonly BuscaService _service;

    public BuscaServiceTests()
    {
        _buscaRepository = Substitute.For<IBuscaRepository>();
        _service = new BuscaService(_buscaRepository);
    }

    [Theory]
    [InlineData("", "Relatório", 30)]
    [InlineData("sigilo", "", 30)]
    [InlineData("sigilo", "Relatório", 0)]
    [InlineData("sigilo", "Relatório", 366)]
    public async Task PesquisarAsync_DeveLancarExcecao_QuandoParametrosForaDasRegras(string termo, string finalidade, int prazo)
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.PesquisarAsync(Profissional, termo, finalidade, prazo, false));

        _ = _buscaRepository.DidNotReceiveWithAnyArgs()
            .BuscarPaginasFtsAsync(default, default!, default!, default, default);
    }

    [Fact]
    public async Task PesquisarAsync_DeveChamarRepositorioComTrimERetornarResultados()
    {
        IReadOnlyList<ResultadoBuscaDto> encontrados =
        [
            new ResultadoBuscaDto { PaginaId = 2, Titulo = "CRAS/SUAS", NumeroArquivo = 152, NumeroImpresso = 148 }
        ];

        _buscaRepository
            .BuscarPaginasFtsAsync(1, "sigilo", "Relatório CRAS", 30, false)
            .Returns((encontrados, 14L));

        var resposta = await _service.PesquisarAsync(Profissional, "  sigilo ", " Relatório CRAS ", 30, false);

        Assert.Equal("sigilo", resposta.Termo);
        Assert.Equal(14L, resposta.TempoMs);
        Assert.Single(resposta.Resultados);
    }

    [Fact]
    public async Task PesquisarAsync_DeveUsarUsuarioDoAuthData()
    {
        _buscaRepository
            .BuscarPaginasFtsAsync(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<int>(), Arg.Any<bool>())
            .Returns(((IReadOnlyList<ResultadoBuscaDto>)[], 0L));

        await _service.PesquisarAsync(new AuthData(77, TipoUsuario.Estudante), "sigilo", "Estudo", 10, true);

        _ = _buscaRepository.Received(1).BuscarPaginasFtsAsync(77, "sigilo", "Estudo", 10, true);
    }
}
