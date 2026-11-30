using System.Net;
using System.Reflection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Npgsql;
using Observatorio.Api.Erros;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Enums;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Persistence.Data;

namespace Observatorio.Tests;

public class ErroApiTests
{
    private const string Codigo = "ABCD2345";

    private readonly ILogErroService _logErro;
    private readonly IWebHostEnvironment _env;
    private readonly ErroApi _erroApi;
    private readonly DefaultHttpContext _http;

    public ErroApiTests()
    {
        _logErro = Substitute.For<ILogErroService>();
        _logErro.Registrar(Arg.Any<Exception>(), Arg.Any<ContextoErro>()).Returns(Codigo);

        _env = Substitute.For<IWebHostEnvironment>();
        _env.EnvironmentName.Returns(Environments.Production);

        _erroApi = new ErroApi(_logErro, Options.Create(JwtIssuerOptionsTests.CriarOpcoes()), _env);

        _http = new DefaultHttpContext();
        _http.Request.Method = "POST";
        _http.Request.Path = "/api/acervo/publicacoes";
        _http.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.7");
    }

    private RetornoApi Retorno(Microsoft.AspNetCore.Mvc.ObjectResult resultado)
        => Assert.IsType<RetornoApi>(resultado.Value);

    private void NaoDeveLogar()
        => _logErro.DidNotReceiveWithAnyArgs().Registrar(default!, default!);

    [Fact]
    public void Tratar_RegraNegocio_Deve400AvisoComMensagemOriginalSemLog()
    {
        var resultado = _erroApi.Tratar(new RegraNegocioException("Informe o título."), _http);

        Assert.Equal(StatusCodes.Status400BadRequest, resultado.StatusCode);
        var retorno = Retorno(resultado);
        Assert.Equal(RetornoApi.StatusAviso, retorno.Status);
        Assert.Equal("Informe o título.", retorno.Message);
        Assert.Null(retorno.CodigoErro);
        NaoDeveLogar();
    }

    [Fact]
    public void Tratar_NaoAutenticado_Deve401Erro()
    {
        var resultado = _erroApi.Tratar(new NaoAutenticadoException("Sessão expirada."), _http);

        Assert.Equal(StatusCodes.Status401Unauthorized, resultado.StatusCode);
        Assert.Equal(RetornoApi.StatusErro, Retorno(resultado).Status);
        Assert.Equal("Sessão expirada.", Retorno(resultado).Message);
        Assert.Null(Retorno(resultado).CodigoErro);
        NaoDeveLogar();
    }

    [Fact]
    public void Tratar_AcessoNegado_Deve403AcessoNegado()
    {
        var resultado = _erroApi.Tratar(new AcessoNegadoException("Sem permissão."), _http);

        Assert.Equal(StatusCodes.Status403Forbidden, resultado.StatusCode);
        Assert.Equal(RetornoApi.StatusAcessoNegado, Retorno(resultado).Status);
        Assert.Equal("Sem permissão.", Retorno(resultado).Message);
        NaoDeveLogar();
    }

    [Fact]
    public void Tratar_BadHttpRequest_Deve400AvisoGenerico()
    {
        var resultado = _erroApi.Tratar(new BadHttpRequestException("Request body too large. detalhes internos"), _http);

        Assert.Equal(StatusCodes.Status400BadRequest, resultado.StatusCode);
        Assert.Equal(RetornoApi.StatusAviso, Retorno(resultado).Status);
        Assert.Equal(ErroApi.MensagemRequisicaoInvalida, Retorno(resultado).Message);
        NaoDeveLogar();
    }

    [Theory]
    [InlineData(PostgresErrorCodes.UniqueViolation, "duplicate key", "usuario_email_key", "e-mail")]
    [InlineData(PostgresErrorCodes.CheckViolation, "check", "consulta_prazo_guarda_dias_check", "365")]
    [InlineData(PostgresErrorCodes.RaiseException, "Operacao bloqueada: padrao de CPF detectado.", null, "sigilo profissional")]
    [InlineData(PostgresErrorCodes.StringDataRightTruncation, "value too long for type character varying(200)", null, "tamanho permitido")]
    [InlineData(PostgresErrorCodes.ForeignKeyViolation, "fk", "pagina_versao_id_fkey", "registros relacionados")]
    public void Tratar_RegraDoBanco_Deve400AvisoTraduzidoSemLog(string sqlState, string mensagem, string? constraint, string trecho)
    {
        var resultado = _erroApi.Tratar(TradutorErroBancoTests.Pg(sqlState, mensagem, constraint), _http);

        Assert.Equal(StatusCodes.Status400BadRequest, resultado.StatusCode);
        var retorno = Retorno(resultado);
        Assert.Equal(RetornoApi.StatusAviso, retorno.Status);
        Assert.Contains(trecho, retorno.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Null(retorno.CodigoErro);
        NaoDeveLogar();
    }

    [Fact]
    public void Tratar_PostgresDesconhecido_Deve500ComMensagemDeFalhaDoBancoECodigo()
    {
        var pg = TradutorErroBancoTests.Pg(PostgresErrorCodes.UndefinedTable, "relation \"usuario_secreto\" does not exist");

        var resultado = _erroApi.Tratar(pg, _http);

        Assert.Equal(StatusCodes.Status500InternalServerError, resultado.StatusCode);
        var retorno = Retorno(resultado);
        Assert.Equal(RetornoApi.StatusErro, retorno.Status);
        Assert.Equal(TradutorErroBanco.MensagemFalhaBanco, retorno.Message);
        Assert.DoesNotContain("usuario_secreto", retorno.Message);
        Assert.Equal(Codigo, retorno.CodigoErro);
        _logErro.Received(1).Registrar(pg, Arg.Any<ContextoErro>());
    }

    [Fact]
    public void Tratar_ErroGenerico_Deve500ComMensagemGenericaECodigo()
    {
        var ex = new InvalidOperationException("Connection string Host=db;Password=segredo");

        var resultado = _erroApi.Tratar(ex, _http);

        Assert.Equal(StatusCodes.Status500InternalServerError, resultado.StatusCode);
        var retorno = Retorno(resultado);
        Assert.Equal(RetornoApi.StatusErro, retorno.Status);
        Assert.Equal(ErroApi.MensagemGenerica, retorno.Message);
        Assert.DoesNotContain("segredo", retorno.Message);
        Assert.Equal(Codigo, retorno.CodigoErro);
        _logErro.Received(1).Registrar(ex, Arg.Any<ContextoErro>());
    }

    [Fact]
    public void Tratar_EmDevelopment_DeveMostrarMensagemReal()
    {
        _env.EnvironmentName.Returns(Environments.Development);

        var generico = Retorno(_erroApi.Tratar(new InvalidOperationException("detalhe real"), _http));
        var banco = Retorno(_erroApi.Tratar(TradutorErroBancoTests.Pg(PostgresErrorCodes.UndefinedTable, "relation \"x\" does not exist"), _http));

        Assert.Equal("detalhe real", generico.Message);
        Assert.Equal(Codigo, generico.CodigoErro);
        Assert.Contains("relation \"x\" does not exist", banco.Message);
    }

    [Fact]
    public void Tratar_EmDevelopment_RegraNegocioContinuaAviso()
    {
        _env.EnvironmentName.Returns(Environments.Development);

        var resultado = _erroApi.Tratar(new RegraNegocioException("regra"), _http);

        Assert.Equal(StatusCodes.Status400BadRequest, resultado.StatusCode);
        NaoDeveLogar();
    }

    [Fact]
    public void Tratar_DeveDesembrulharAggregateException()
    {
        var resultado = _erroApi.Tratar(new AggregateException(new RegraNegocioException("interna")), _http);

        Assert.Equal(StatusCodes.Status400BadRequest, resultado.StatusCode);
        Assert.Equal("interna", Retorno(resultado).Message);
        NaoDeveLogar();
    }

    [Fact]
    public void Tratar_DeveDesembrulharAggregateComTargetInvocation()
    {
        var ex = new AggregateException(new TargetInvocationException(new AcessoNegadoException("negado")));

        var resultado = _erroApi.Tratar(ex, _http);

        Assert.Equal(StatusCodes.Status403Forbidden, resultado.StatusCode);
        Assert.Equal("negado", Retorno(resultado).Message);
    }

    [Fact]
    public void Tratar_DeveDesembrulharRegraDoBancoDentroDeAggregate()
    {
        var ex = new AggregateException(TradutorErroBancoTests.Pg(PostgresErrorCodes.UniqueViolation, "dup", "lei_numero_key"));

        var resultado = _erroApi.Tratar(ex, _http);

        Assert.Equal(StatusCodes.Status400BadRequest, resultado.StatusCode);
        Assert.Contains("lei", Retorno(resultado).Message!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Tratar_AggregateDeErroReal_Deve500EMensagemGenerica()
    {
        var ex = new AggregateException(new NullReferenceException("x"));

        var resultado = _erroApi.Tratar(ex, _http);

        Assert.Equal(StatusCodes.Status500InternalServerError, resultado.StatusCode);
        Assert.Equal(ErroApi.MensagemGenerica, Retorno(resultado).Message);
        Assert.Equal(Codigo, Retorno(resultado).CodigoErro);
    }

    [Fact]
    public void Tratar_DeveRegistrarContextoComUsuarioDoTokenValido()
    {
        var token = JwtIssuerOptionsTests.CriarOpcoes().Token(new AuthData(31, TipoUsuario.Profissional));
        _http.Request.Headers.Authorization = "Bearer " + token;
        _http.Items[LogErroActionFilter.ChaveParametros] = new Dictionary<string, object?> { ["id"] = 5 };
        ContextoErro? contexto = null;
        _logErro.Registrar(Arg.Any<Exception>(), Arg.Do<ContextoErro>(c => contexto = c)).Returns(Codigo);

        _erroApi.Tratar(new Exception("falha"), _http);

        Assert.NotNull(contexto);
        Assert.Equal(31, contexto.UsuarioId);
        Assert.Equal("POST", contexto.Metodo);
        Assert.Equal("/api/acervo/publicacoes", contexto.Rota);
        Assert.Equal("10.0.0.7", contexto.Ip);
        Assert.Equal(5, contexto.Parametros!["id"]);
    }

    [Fact]
    public void Tratar_NaoDeveConfiarEmTokenForjadoParaOContexto()
    {
        var forjado = JwtIssuerOptionsTests.CriarOpcoes("chave-de-um-atacante-com-mais-de-64-bytes-0123456789abcdefghijklmn")
            .Token(new AuthData(1, TipoUsuario.Curador));
        _http.Request.Headers.Authorization = "Bearer " + forjado;
        _http.Request.QueryString = new QueryString("?filtro=abc");
        ContextoErro? contexto = null;
        _logErro.Registrar(Arg.Any<Exception>(), Arg.Do<ContextoErro>(c => contexto = c)).Returns(Codigo);

        _erroApi.Tratar(new Exception("falha"), _http);

        Assert.NotNull(contexto);
        Assert.Null(contexto.UsuarioId);
        Assert.Equal("abc", contexto.Parametros!["filtro"]);
    }
}
