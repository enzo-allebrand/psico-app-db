using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Enums;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Tests;

public class AuthDataTests
{
    [Fact]
    public void ToTokenSubject_DeveUsarIdEValorNumericoDaPermissao()
    {
        Assert.Equal("7.2", new AuthData(7, TipoUsuario.Curador).ToTokenSubject());
        Assert.Equal("15.4", new AuthData(15, TipoUsuario.Estudante).ToString());
    }

    [Theory]
    [InlineData(TipoUsuario.Profissional)]
    [InlineData(TipoUsuario.Curador)]
    [InlineData(TipoUsuario.Gestor)]
    [InlineData(TipoUsuario.Estudante)]
    public void Parse_DeveFazerIdaEVolta(TipoUsuario tipo)
    {
        var original = new AuthData(123, tipo);

        var lido = AuthData.Parse(original.ToTokenSubject());

        Assert.Equal(123, lido.IdUsuario);
        Assert.Equal(tipo, lido.Permissao);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("7")]
    [InlineData("7.")]
    [InlineData(".2")]
    [InlineData("7.2.1")]
    [InlineData("0.2")]
    [InlineData("-1.2")]
    [InlineData("7.0")]
    [InlineData("7.99")]
    [InlineData("7.x")]
    [InlineData("7.Curador")]
    public void Parse_DeveLancarNaoAutenticado_QuandoSubjectInvalido(string? sub)
    {
        Assert.Throws<NaoAutenticadoException>(() => AuthData.Parse(sub));
    }

    [Fact]
    public void EhCuradorEhGestor_DevemRefletirPermissao()
    {
        Assert.True(new AuthData(1, TipoUsuario.Curador).EhCurador);
        Assert.False(new AuthData(1, TipoUsuario.Curador).EhGestor);
        Assert.True(new AuthData(1, TipoUsuario.Gestor).EhGestor);
        Assert.False(new AuthData(1, TipoUsuario.Profissional).EhCurador);
    }

    [Fact]
    public void PerfisUsuario_DeveConverterTodosOsPerfisNosDoisSentidos()
    {
        foreach (var perfil in PerfisUsuario.Todos)
        {
            Assert.Equal(perfil, PerfisUsuario.ParaPerfil(PerfisUsuario.ParaTipo(perfil)));
        }

        Assert.Equal(TipoUsuario.Curador, PerfisUsuario.ParaTipo(" CURADOR "));
        Assert.Equal(TipoUsuario.Administrador, PerfisUsuario.ParaTipo("admin"));
        Assert.Throws<ArgumentOutOfRangeException>(() => PerfisUsuario.ParaTipo("superusuario"));
        Assert.Throws<ArgumentOutOfRangeException>(() => PerfisUsuario.ParaTipo(null));
    }
}
