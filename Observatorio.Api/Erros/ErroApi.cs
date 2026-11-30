using Microsoft.AspNetCore.Mvc;
using Observatorio.Api.Auth;
using Observatorio.Application.Services;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Persistence.Data;
using Npgsql;
using Microsoft.Extensions.Options;

namespace Observatorio.Api.Erros;

// Ponto único de resposta a erro (LogErroActionFilter, ObservatorioControllerBase.TratarErro, ErrorController):
//  - RegraNegocioException: 400, "aviso", mensagem original, sem log.
//  - regra garantida pelo banco (trigger RAISE EXCEPTION, UNIQUE, CHECK, FK, tamanho): 400, "aviso", mensagem traduzida.
//  - NaoAutenticadoException: 401, "error".  AcessoNegadoException: 403, "acesso_negado".
//  - demais: 500, "error", mensagem genérica + código registrado no log (em Development, a mensagem real).
public class ErroApi
{
    public const string MensagemGenerica = "Ocorreu um erro inesperado ao processar sua solicitação.";
    public const string MensagemRequisicaoInvalida = "Requisição inválida ou arquivo acima do limite permitido.";

    private readonly ILogErroService _logErroService;
    private readonly JwtIssuerOptions _jwtOptions;
    private readonly IWebHostEnvironment _env;

    public ErroApi(ILogErroService logErroService, IOptions<JwtIssuerOptions> jwtOptions, IWebHostEnvironment env)
    {
        _logErroService = logErroService;
        _jwtOptions = jwtOptions.Value;
        _env = env;
    }

    public ObjectResult Tratar(Exception ex, HttpContext httpContext)
    {
        var erro = LogErroService.Desembrulhar(ex);
        var regraDoBanco = TradutorErroBanco.TraduzirRegra(erro);

        var (statusCode, retorno) = erro switch
        {
            RegraNegocioException => (StatusCodes.Status400BadRequest, RetornoApi.Aviso(erro.Message)),
            NaoAutenticadoException => (StatusCodes.Status401Unauthorized, RetornoApi.Erro(erro.Message)),
            AcessoNegadoException => (StatusCodes.Status403Forbidden, RetornoApi.AcessoNegado(erro.Message)),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, RetornoApi.Aviso(MensagemRequisicaoInvalida)),
            _ when regraDoBanco is not null => (StatusCodes.Status400BadRequest, RetornoApi.Aviso(regraDoBanco)),
            _ => (StatusCodes.Status500InternalServerError, ErroReal(ex, erro, httpContext))
        };

        return new ObjectResult(retorno) { StatusCode = statusCode };
    }

    // Exceção que escapou do MVC e caiu no UseExceptionHandler.
    public string RegistrarMiddleware(Exception ex, HttpContext httpContext, string? rotaOriginal)
    {
        var contexto = MontarContexto(httpContext);
        contexto.Rota = rotaOriginal ?? contexto.Rota;
        return _logErroService.Registrar(ex, contexto);
    }

    public ContextoErro MontarContexto(HttpContext httpContext)
    {
        var parametros = httpContext.Items[LogErroActionFilter.ChaveParametros] as IDictionary<string, object?>
                         ?? httpContext.Request.Query.ToDictionary(x => x.Key, x => (object?)x.Value.ToString());

        return new ContextoErro
        {
            UsuarioId = LerUsuarioId(httpContext),
            Ip = httpContext.Connection.RemoteIpAddress?.ToString(),
            Metodo = httpContext.Request.Method,
            Rota = httpContext.Request.Path.Value,
            Parametros = parametros
        };
    }

    private RetornoApi ErroReal(Exception ex, Exception erro, HttpContext httpContext)
    {
        var mensagem = _env.IsDevelopment()
            ? erro.Message
            : erro is PostgresException ? TradutorErroBanco.MensagemFalhaBanco : MensagemGenerica;

        var retorno = RetornoApi.Erro(mensagem);
        retorno.CodigoErro = _logErroService.Registrar(ex, MontarContexto(httpContext));
        return retorno;
    }

    private int? LerUsuarioId(HttpContext httpContext)
    {
        var header = httpContext.Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(header))
        {
            return null;
        }

        try
        {
            return _jwtOptions.GetAuthData(header).IdUsuario;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
