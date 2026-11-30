using System.Reflection;
using Microsoft.Extensions.Logging;
using Observatorio.Application.Services;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Tests;

public class LogErroServiceTests
{
    [Fact]
    public void Registrar_DeveDevolverCodigoDe8CaracteresSemAmbiguos()
    {
        var service = new LogErroService(Substitute.For<ILogger<LogErroService>>());

        var codigos = Enumerable.Range(0, 50)
            .Select(_ => service.Registrar(new Exception("x"), new ContextoErro()))
            .ToList();

        Assert.All(codigos, c =>
        {
            Assert.Equal(8, c.Length);
            Assert.Matches("^[A-HJ-NP-Z2-9]{8}$", c);
        });
        Assert.True(codigos.Distinct().Count() > 45);
    }

    [Fact]
    public void Registrar_NaoDeveLancar_QuandoLoggerFalha()
    {
        var logger = new LoggerQuebrado();
        var service = new LogErroService(logger);

        var codigo = service.Registrar(new Exception("x"), new ContextoErro { Parametros = new Dictionary<string, object?> { ["senha"] = "123" } });

        Assert.Equal(8, codigo.Length);
        Assert.True(logger.Chamado);
    }

    private sealed class LoggerQuebrado : ILogger<LogErroService>
    {
        public bool Chamado { get; private set; }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            Chamado = true;
            throw new InvalidOperationException("logger quebrado");
        }
    }

    [Fact]
    public void Desembrulhar_DeveRemoverAggregateETargetInvocation()
    {
        var real = new RegraNegocioException("real");

        Assert.Same(real, LogErroService.Desembrulhar(new AggregateException(new TargetInvocationException(new AggregateException(real)))));
        Assert.Same(real, LogErroService.Desembrulhar(real));

        var vazia = new AggregateException();
        Assert.Same(vazia, LogErroService.Desembrulhar(vazia));
    }

    [Fact]
    public void EhErroDeDominio_DeveReconhecerSoExcecoesDeDominio()
    {
        Assert.True(LogErroService.EhErroDeDominio(new RegraNegocioException("a")));
        Assert.True(LogErroService.EhErroDeDominio(new AcessoNegadoException("a")));
        Assert.True(LogErroService.EhErroDeDominio(new NaoAutenticadoException("a")));
        Assert.True(LogErroService.EhErroDeDominio(new AggregateException(new RegraNegocioException("a"))));
        Assert.False(LogErroService.EhErroDeDominio(new InvalidOperationException("a")));
    }
}
