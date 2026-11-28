using Moq;
using Observatorio.Application.Interfaces;
using Observatorio.Application.Services;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Tests;

public class AuthServiceTests
{
    private readonly Mock<IUsuarioRepository> _usuarioRepositoryMock;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _usuarioRepositoryMock = new Mock<IUsuarioRepository>();
        _service = new AuthService(_usuarioRepositoryMock.Object);
    }

    [Theory]
    [InlineData("", "123456")]
    [InlineData("ana@cras.rs.gov.br", "")]
    [InlineData("   ", "   ")]
    public async Task AutenticarAsync_DeveLancarExcecao_QuandoEmailOuSenhaVazios(string email, string senha)
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.AutenticarAsync(email, senha));
        _usuarioRepositoryMock.Verify(r => r.ObterPorEmailAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task AutenticarAsync_DeveRetornarUsuario_QuandoEmailESenhaMd5Validos()
    {
        var usuario = new Usuario
        {
            Id = 1,
            Nome = "Ana Paula",
            Email = "ana@cras.rs.gov.br",
            Senha = AuthService.GerarMd5("123456"),
            Perfil = PerfisUsuario.Profissional,
            Municipio = "Três de Maio"
        };

        _usuarioRepositoryMock
            .Setup(r => r.ObterPorEmailAsync("ana@cras.rs.gov.br"))
            .ReturnsAsync(usuario);

        var resultado = await _service.AutenticarAsync("  ANA@CRAS.RS.GOV.BR ", "123456");

        Assert.NotNull(resultado);
        Assert.Equal(1, resultado.Id);
    }

    [Fact]
    public async Task AutenticarAsync_DeveRetornarNull_QuandoSenhaIncorreta()
    {
        var usuario = new Usuario
        {
            Id = 1,
            Email = "ana@cras.rs.gov.br",
            Senha = AuthService.GerarMd5("123456")
        };

        _usuarioRepositoryMock
            .Setup(r => r.ObterPorEmailAsync("ana@cras.rs.gov.br"))
            .ReturnsAsync(usuario);

        var resultado = await _service.AutenticarAsync("ana@cras.rs.gov.br", "senha_errada");

        Assert.Null(resultado);
    }

    [Fact]
    public async Task RegistrarUsuarioAsync_DeveLancarExcecao_QuandoSenhaCurta()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.RegistrarUsuarioAsync("João", "joao@teste.com", "123", "123", "estudante", "Santa Rosa"));
    }

    [Fact]
    public async Task RegistrarUsuarioAsync_DeveLancarExcecao_QuandoConfirmacaoNaoConfere()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.RegistrarUsuarioAsync("João", "joao@teste.com", "123456", "654321", "estudante", "Santa Rosa"));
    }

    [Fact]
    public async Task RegistrarUsuarioAsync_DeveLancarExcecao_QuandoPerfilInvalido()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.RegistrarUsuarioAsync("João", "joao@teste.com", "123456", "123456", "admin_invalido", "Santa Rosa"));
    }

    [Fact]
    public async Task RegistrarUsuarioAsync_DeveSalvarComHashMd5ENormalizado_QuandoDadosValidos()
    {
        Usuario? capturado = null;
        _usuarioRepositoryMock
            .Setup(r => r.CriarAsync(It.IsAny<Usuario>()))
            .Callback<Usuario>(u => capturado = u)
            .ReturnsAsync(42);

        var criado = await _service.RegistrarUsuarioAsync(
            "  Maria Souza ",
            "  MARIA@SETREM.EDU.BR ",
            "123456",
            "123456",
            "ESTUDANTE",
            "  Horizontina ");

        Assert.Equal(42, criado.Id);
        Assert.NotNull(capturado);
        Assert.Equal("Maria Souza", capturado.Nome);
        Assert.Equal("maria@setrem.edu.br", capturado.Email);
        Assert.Equal("e10adc3949ba59abbe56e057f20f883e", capturado.Senha);
        Assert.Equal("estudante", capturado.Perfil);
        Assert.Equal("Horizontina", capturado.Municipio);
    }
}
