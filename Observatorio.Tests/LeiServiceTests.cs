using Observatorio.Application.Services;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Repositories;

namespace Observatorio.Tests;

public class LeiServiceTests
{
    private readonly ILeiRepository _leiRepository;
    private readonly IAcervoRepository _acervoRepository;
    private readonly LeiService _service;

    public LeiServiceTests()
    {
        _leiRepository = Substitute.For<ILeiRepository>();
        _acervoRepository = Substitute.For<IAcervoRepository>();
        _service = new LeiService(_leiRepository, _acervoRepository);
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
        _leiRepository.CriarLeiAsync(Arg.Any<Lei>()).Returns(7);

        var id = await _service.CriarLeiAsync(
            " 8.069/1990 ",
            new DateTime(1990, 7, 13),
            " Estatuto da Criança e do Adolescente ",
            "Em vigor",
            DateTime.Today,
            2,
            null);

        Assert.Equal(7, id);
        await _leiRepository.Received(1).CriarLeiAsync(Arg.Is<Lei>(l =>
            l.Numero == "8.069/1990" &&
            l.Ementa == "Estatuto da Criança e do Adolescente" &&
            l.SituacaoVigencia == "Em vigor"));
    }

    [Fact]
    public async Task AtualizarVigenciaAsync_DeveLancarExcecao_QuandoSituacaoInvalida()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.AtualizarVigenciaAsync(1, "Suspensa", DateTime.Today, null));
    }
}
