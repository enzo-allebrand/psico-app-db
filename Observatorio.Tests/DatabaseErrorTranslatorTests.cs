using Npgsql;
using Observatorio.Domain.Exceptions;
using Observatorio.Web.Security;

namespace Observatorio.Tests;

public class DatabaseErrorTranslatorTests
{
    [Fact]
    public void Traduzir_DeveRetornarMensagemOriginal_QuandoRegraNegocioException()
    {
        var msg = DatabaseErrorTranslator.Traduzir(new RegraNegocioException("Regra específica falhou."));
        Assert.Equal("Regra específica falhou.", msg);
    }

    [Fact]
    public void Traduzir_DeveTraduzirBloqueioCpfLgpd()
    {
        var pgEx = new PostgresException(
            "Operacao bloqueada: padrao de CPF detectado.",
            "ERROR",
            "ERROR",
            PostgresErrorCodes.RaiseException);

        var msg = DatabaseErrorTranslator.Traduzir(pgEx);

        Assert.Contains("sigilo profissional", msg, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("CPF", msg, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Traduzir_DeveTraduzirBloqueioExclusaoVersao()
    {
        var pgEx = new PostgresException(
            "Versao de arquivo (id=1) nao pode ser apagada (RN-N02).",
            "ERROR",
            "ERROR",
            PostgresErrorCodes.RaiseException);

        var msg = DatabaseErrorTranslator.Traduzir(pgEx);

        Assert.Contains("preservação documental", msg, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Traduzir_DeveTraduzirEmailDuplicado()
    {
        var pgEx = new PostgresException(
            "duplicate key value",
            "ERROR",
            "ERROR",
            PostgresErrorCodes.UniqueViolation,
            constraintName: "usuario_email_key");

        var msg = DatabaseErrorTranslator.Traduzir(pgEx);

        Assert.Contains("e-mail", msg, StringComparison.OrdinalIgnoreCase);
    }
}
