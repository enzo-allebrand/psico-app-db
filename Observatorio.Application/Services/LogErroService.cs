using System.Reflection;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Observatorio.Common;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Application.Services;

// Erro real vai para o ILogger (saída do container) com um código de 8 caracteres, que também é devolvido
// ao usuário: o suporte procura o código no log. Parâmetros passam pelo JsonLog (senha/token mascarados).
// Não grava em tabela: o schema da Etapa 3 não recebe tabelas novas (auditoria de dados é o log_auditoria).
public class LogErroService : ILogErroService
{
    private const string CaracteresCodigo = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int TamanhoCodigo = 8;

    private readonly ILogger<LogErroService> _logger;

    public LogErroService(ILogger<LogErroService> logger)
    {
        _logger = logger;
    }

    public string Registrar(Exception ex, ContextoErro contexto)
    {
        var codigo = RandomNumberGenerator.GetString(CaracteresCodigo, TamanhoCodigo);

        try
        {
            _logger.LogError(ex,
                "Erro {CodigoErro} em {Metodo} {Rota} (usuário {UsuarioId}, IP {Ip}). Parâmetros: {Parametros}",
                codigo, contexto.Metodo, contexto.Rota, contexto.UsuarioId, contexto.Ip, JsonLog.Serializar(contexto.Parametros));
        }
        catch (Exception)
        {
            // O registro do erro nunca pode mudar a resposta.
        }

        return codigo;
    }

    public void RegistrarInterno(Exception ex, AuthData? auth = null)
        => Registrar(ex, new ContextoErro { UsuarioId = auth?.IdUsuario, Metodo = "INTERNO" });

    // AggregateException e TargetInvocationException escondem a exceção real.
    public static Exception Desembrulhar(Exception ex)
    {
        while (ex is AggregateException or TargetInvocationException && ex.InnerException is not null)
        {
            ex = ex.InnerException;
        }

        return ex;
    }

    // Exceções de domínio têm mensagem para o usuário e não são erro.
    public static bool EhErroDeDominio(Exception ex)
        => Desembrulhar(ex) is RegraNegocioException or AcessoNegadoException or NaoAutenticadoException;
}
