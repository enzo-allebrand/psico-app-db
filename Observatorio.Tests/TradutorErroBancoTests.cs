using Npgsql;
using Observatorio.Domain.Exceptions;
using Observatorio.Persistence.Data;

namespace Observatorio.Tests;

public class TradutorErroBancoTests
{
    internal static PostgresException Pg(string sqlState, string mensagem = "erro", string? constraint = null)
        => new(mensagem, "ERROR", "ERROR", sqlState, constraintName: constraint);

    [Fact]
    public void TraduzirRegra_DeveRetornarNull_QuandoNaoForPostgresException()
    {
        // RegraNegocioException não passa pelo tradutor: o ErroApi já devolve a mensagem original.
        Assert.Null(TradutorErroBanco.TraduzirRegra(new RegraNegocioException("Regra específica falhou.")));
        Assert.Null(TradutorErroBanco.TraduzirRegra(new InvalidOperationException("x")));
    }

    [Fact]
    public void TraduzirRegra_DeveTraduzirBloqueioCpfLgpd()
    {
        var msg = TradutorErroBanco.TraduzirRegra(Pg(PostgresErrorCodes.RaiseException, "Operacao bloqueada: padrao de CPF detectado."));

        Assert.NotNull(msg);
        Assert.Contains("sigilo profissional", msg, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("CPF", msg, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TraduzirRegra_DeveTraduzirBloqueioExclusaoVersao()
    {
        var msg = TradutorErroBanco.TraduzirRegra(Pg(PostgresErrorCodes.RaiseException, "Versao de arquivo (id=1) nao pode ser apagada (RN-N02)."));

        Assert.NotNull(msg);
        Assert.Contains("preservação documental", msg, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TraduzirRegra_DeveTraduzirHomologacaoSemPerfilCurador()
    {
        var msg = TradutorErroBanco.TraduzirRegra(Pg(PostgresErrorCodes.RaiseException, "Apenas usuario com perfil curador pode homologar."));

        Assert.NotNull(msg);
        Assert.Contains("Curador", msg);
    }

    [Fact]
    public void TraduzirRegra_DeveDevolverMensagemDoTrigger_QuandoRaiseDesconhecido()
    {
        Assert.Equal("Regra X violada.", TradutorErroBanco.TraduzirRegra(Pg(PostgresErrorCodes.RaiseException, "Regra X violada.")));
    }

    [Fact]
    public void TraduzirRegra_DeveTraduzirEmailDuplicado()
    {
        var msg = TradutorErroBanco.TraduzirRegra(Pg(PostgresErrorCodes.UniqueViolation, "duplicate key value", "usuario_email_key"));

        Assert.NotNull(msg);
        Assert.Contains("e-mail", msg, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TraduzirRegra_DeveUsarMensagemGenericaDeDuplicidade_QuandoConstraintDesconhecida()
    {
        Assert.Equal("Este registro já existe no sistema.",
            TradutorErroBanco.TraduzirRegra(Pg(PostgresErrorCodes.UniqueViolation, "dup", "qualquer_key")));
    }

    [Theory]
    [InlineData("consulta_prazo_guarda_dias_check", "365")]
    [InlineData("vinculoedicao_check", "diferentes")]
    [InlineData("outra_check", "regras de validação")]
    public void TraduzirRegra_DeveTraduzirCheckViolation(string constraint, string trecho)
    {
        var msg = TradutorErroBanco.TraduzirRegra(Pg(PostgresErrorCodes.CheckViolation, "check", constraint));

        Assert.NotNull(msg);
        Assert.Contains(trecho, msg);
    }

    [Fact]
    public void TraduzirRegra_DeveTraduzirForeignKeyETamanho()
    {
        Assert.Contains("registros relacionados", TradutorErroBanco.TraduzirRegra(Pg(PostgresErrorCodes.ForeignKeyViolation))!);
        Assert.Contains("tamanho permitido", TradutorErroBanco.TraduzirRegra(Pg(PostgresErrorCodes.StringDataRightTruncation))!);
    }

    [Theory]
    [InlineData(PostgresErrorCodes.UndefinedTable)]
    [InlineData(PostgresErrorCodes.SerializationFailure)]
    [InlineData(PostgresErrorCodes.InsufficientPrivilege)]
    [InlineData(PostgresErrorCodes.SyntaxError)]
    public void TraduzirRegra_DeveRetornarNull_QuandoErroRealDoBanco(string sqlState)
    {
        Assert.Null(TradutorErroBanco.TraduzirRegra(Pg(sqlState, "relation \"x\" does not exist")));
    }
}
