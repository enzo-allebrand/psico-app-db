using Observatorio.Application.Services;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Enums;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging.Abstractions;

namespace Observatorio.Tests;

public class UsuarioServiceTests
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly UsuarioService _service;

    public UsuarioServiceTests()
    {
        _usuarioRepository = Substitute.For<IUsuarioRepository>();
        _service = new UsuarioService(_usuarioRepository, NullLogger<UsuarioService>.Instance);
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
    public async Task RegistrarUsuarioAsync_DeveLancarExcecao_QuandoCamposObrigatoriosVazios()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.RegistrarUsuarioAsync(" ", "joao@teste.com", "123456", "123456", "estudante", "Santa Rosa"));
        _ = _usuarioRepository.DidNotReceiveWithAnyArgs().CriarAsync(default!);
    }

    [Fact]
    public async Task RegistrarUsuarioAsync_DeveSalvarComHashMd5ENormalizado_QuandoDadosValidos()
    {
        Usuario? capturado = null;
        _usuarioRepository
            .CriarAsync(Arg.Do<Usuario>(u => capturado = u))
            .Returns(42);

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

    [Fact]
    public async Task ObterUsuarioLogadoAsync_DeveMapearUsuarioSemSenha()
    {
        _usuarioRepository.ObterPorIdAsync(4).Returns(new Usuario
        {
            Id = 4,
            Nome = "Gestora",
            Email = "g@x.br",
            Senha = "hash",
            Perfil = PerfisUsuario.Gestor,
            Municipio = "Ijuí"
        });

        var logado = await _service.ObterUsuarioLogadoAsync(new AuthData(4, TipoUsuario.Gestor));

        Assert.Equal(4, logado.Id);
        Assert.Equal("Gestora", logado.Nome);
        Assert.Equal("gestor", logado.Perfil);
        Assert.True(logado.IsGestor);
        Assert.False(logado.IsCurador);
        Assert.DoesNotContain(typeof(UsuarioLogadoDTO).GetProperties(), p => p.Name.Contains("Senha", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("curador")]
    [InlineData("gestor")]
    [InlineData("admin")]
    public async Task RegistrarUsuarioAsync_NaoDeixaEscolherPerfilAdministrativo(string perfil)
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.RegistrarUsuarioAsync("João", "joao@teste.com", "123456", "123456", perfil, "Santa Rosa"));
        _ = _usuarioRepository.DidNotReceiveWithAnyArgs().CriarAsync(default!);
    }

    [Fact]
    public async Task AlterarPerfilAsync_AtribuiPerfilNormalizado()
    {
        _usuarioRepository.ObterPorIdAsync(7).Returns(new Usuario { Id = 7, Perfil = PerfisUsuario.Estudante });

        await _service.AlterarPerfilAsync(new AuthData(1, TipoUsuario.Administrador), 7, " CURADOR ");

        await _usuarioRepository.Received(1).AtualizarPerfilAsync(7, "curador");
    }

    [Fact]
    public async Task AlterarPerfilAsync_RecusaOProprioPerfilPerfilInvalidoEUsuarioInexistente()
    {
        var admin = new AuthData(1, TipoUsuario.Administrador);
        _usuarioRepository.ObterPorIdAsync(Arg.Any<int>()).Returns((Usuario?)null);

        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.AlterarPerfilAsync(admin, 1, "estudante"));
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.AlterarPerfilAsync(admin, 7, "superusuario"));
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.AlterarPerfilAsync(admin, 7, "gestor"));
        await _usuarioRepository.DidNotReceiveWithAnyArgs().AtualizarPerfilAsync(default, default!);
    }

    [Fact]
    public async Task ObterUsuarioLogadoAsync_MarcaAdministrador()
    {
        _usuarioRepository.ObterPorIdAsync(1).Returns(new Usuario { Id = 1, Nome = "Enzo", Perfil = PerfisUsuario.Admin });

        var logado = await _service.ObterUsuarioLogadoAsync(new AuthData(1, TipoUsuario.Administrador));

        Assert.True(logado.IsAdmin);
        Assert.False(logado.IsCurador);
    }

    [Fact]
    public async Task ObterUsuarioLogadoAsync_DeveLancarNaoAutenticado_QuandoUsuarioNaoExiste()
    {
        _usuarioRepository.ObterPorIdAsync(Arg.Any<int>()).Returns((Usuario?)null);

        await Assert.ThrowsAsync<NaoAutenticadoException>(() =>
            _service.ObterUsuarioLogadoAsync(new AuthData(99, TipoUsuario.Profissional)));
    }
}
