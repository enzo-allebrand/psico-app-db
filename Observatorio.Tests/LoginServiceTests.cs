using Observatorio.Application.Services;
using Observatorio.Common;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Enums;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Repositories;

namespace Observatorio.Tests;

public class LoginServiceTests
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly LoginService _service;

    public LoginServiceTests()
    {
        _usuarioRepository = Substitute.For<IUsuarioRepository>();
        _service = new LoginService(_usuarioRepository);
    }

    [Theory]
    [InlineData("", "123456")]
    [InlineData("ana@cras.rs.gov.br", "")]
    [InlineData("   ", "   ")]
    public async Task LogarAsync_DeveLancarRegraNegocio_QuandoEmailOuSenhaVazios(string email, string senha)
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.LogarAsync(email, senha));
        _ = _usuarioRepository.DidNotReceiveWithAnyArgs().ObterPorEmailAsync(default!);
    }

    [Fact]
    public async Task LogarAsync_DeveRetornarAuthEUsuario_QuandoEmailESenhaMd5Validos()
    {
        var usuario = new Usuario
        {
            Id = 1,
            Nome = "Ana Paula",
            Email = "ana@cras.rs.gov.br",
            Senha = Criptografia.GerarMd5("123456"),
            Perfil = PerfisUsuario.Profissional,
            Municipio = "Três de Maio"
        };

        _usuarioRepository.ObterPorEmailAsync("ana@cras.rs.gov.br").Returns(usuario);

        var resultado = await _service.LogarAsync("  ANA@CRAS.RS.GOV.BR ", "123456");

        Assert.NotNull(resultado);
        Assert.Equal(1, resultado.Auth.IdUsuario);
        Assert.Equal(TipoUsuario.Profissional, resultado.Auth.Permissao);
        Assert.Equal(1, resultado.Usuario.Id);
        Assert.Equal("Ana Paula", resultado.Usuario.Nome);
        Assert.False(resultado.Usuario.IsCurador);
        Assert.False(resultado.Usuario.IsGestor);
    }

    [Fact]
    public async Task LogarAsync_DeveMapearPerfilCurador()
    {
        _usuarioRepository.ObterPorEmailAsync("cur@x.br").Returns(new Usuario
        {
            Id = 9,
            Email = "cur@x.br",
            Senha = Criptografia.GerarMd5("abcd"),
            Perfil = PerfisUsuario.Curador
        });

        var resultado = await _service.LogarAsync("cur@x.br", "abcd");

        Assert.Equal(TipoUsuario.Curador, resultado.Auth.Permissao);
        Assert.True(resultado.Usuario.IsCurador);
    }

    [Fact]
    public async Task LogarAsync_DeveLancarNaoAutenticado_QuandoSenhaIncorreta()
    {
        var usuario = new Usuario
        {
            Id = 1,
            Email = "ana@cras.rs.gov.br",
            Senha = Criptografia.GerarMd5("123456"),
            Perfil = PerfisUsuario.Profissional
        };

        _usuarioRepository.ObterPorEmailAsync("ana@cras.rs.gov.br").Returns(usuario);

        var ex = await Assert.ThrowsAsync<NaoAutenticadoException>(() => _service.LogarAsync("ana@cras.rs.gov.br", "senha_errada"));
        Assert.Equal("E-mail ou senha inválidos.", ex.Message);
    }

    [Fact]
    public async Task LogarAsync_DeveLancarMesmaMensagem_QuandoEmailInexistente()
    {
        _usuarioRepository.ObterPorEmailAsync(Arg.Any<string>()).Returns((Usuario?)null);

        var ex = await Assert.ThrowsAsync<NaoAutenticadoException>(() => _service.LogarAsync("ninguem@x.br", "123456"));
        Assert.Equal("E-mail ou senha inválidos.", ex.Message);
    }
}
