using Observatorio.Application.Services;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Enums;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Repositories;

namespace Observatorio.Tests;

public class CuradoriaServiceTests
{
    private static readonly AuthData Curador = new(3, TipoUsuario.Curador);

    private readonly ICuradoriaRepository _curadoriaRepository;
    private readonly IAcervoRepository _acervoRepository;
    private readonly CuradoriaService _service;

    public CuradoriaServiceTests()
    {
        _curadoriaRepository = Substitute.For<ICuradoriaRepository>();
        _acervoRepository = Substitute.For<IAcervoRepository>();
        _service = new CuradoriaService(_curadoriaRepository, _acervoRepository);
    }

    [Fact]
    public async Task CriarClassificacaoAsync_DeveEnviarCuradorIdNulo_QuandoOrigemForIA()
    {
        await _service.CriarClassificacaoAsync(1, 2, "IA", Curador);

        await _curadoriaRepository.Received(1).CriarClassificacaoAsync(1, 2, "IA", null);
    }

    [Fact]
    public async Task CriarClassificacaoAsync_DeveEnviarCuradorIdPreenchido_QuandoOrigemForCurador()
    {
        await _service.CriarClassificacaoAsync(1, 2, "Curador", Curador);

        await _curadoriaRepository.Received(1).CriarClassificacaoAsync(1, 2, "Curador", 3);
    }

    [Fact]
    public async Task CriarClassificacaoAsync_DeveLancarExcecao_QuandoOrigemInvalida()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.CriarClassificacaoAsync(1, 2, "Desconhecida", Curador));
    }

    [Fact]
    public async Task HomologarClassificacaoAsync_DeveLancarExcecao_QuandoIdInvalido()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.HomologarClassificacaoAsync(0, Curador));
    }

    [Fact]
    public async Task HomologarClassificacaoAsync_DeveUsarCuradorDoAuthData()
    {
        await _service.HomologarClassificacaoAsync(9, Curador);

        await _curadoriaRepository.Received(1).HomologarClassificacaoAsync(9, 3);
    }

    [Fact]
    public async Task CriarEixoAsync_DeveLancarExcecao_QuandoNomeVazio()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.CriarEixoAsync("   "));
    }
}
