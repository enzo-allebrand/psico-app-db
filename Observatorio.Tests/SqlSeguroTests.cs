using Observatorio.Common;

namespace Observatorio.Tests;

public class SqlSeguroTests
{
    [Theory]
    [InlineData("abc", "abc")]
    [InlineData("50%", "50\\%")]
    [InlineData("a_b", "a\\_b")]
    [InlineData("c:\\x", "c:\\\\x")]
    [InlineData("%_\\", "\\%\\_\\\\")]
    [InlineData("100\\%", "100\\\\\\%")]
    public void EscaparLike_DeveEscaparCuringasEBarra(string entrada, string esperado)
    {
        Assert.Equal(esperado, SqlSeguro.EscaparLike(entrada));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void EscaparLike_DeveManterNuloOuVazio(string? entrada)
    {
        Assert.Equal(entrada, SqlSeguro.EscaparLike(entrada));
    }

    [Fact]
    public void EscaparLike_NaoDeveAlterarAspas_PoisValorVaiComoParametro()
    {
        Assert.Equal("O'Brien", SqlSeguro.EscaparLike("O'Brien"));
    }

    [Fact]
    public void CaractereEscape_DeveSerBarraInvertida()
    {
        Assert.Equal('\\', SqlSeguro.CaractereEscape);
    }

    [Theory]
    [InlineData(50, 1, 100, 50)]
    [InlineData(0, 1, 100, 1)]
    [InlineData(-5, 1, 100, 1)]
    [InlineData(int.MaxValue, 1, 100, 100)]
    [InlineData(100, 1, 100, 100)]
    public void Limitar_DeveRestringirAoIntervalo(int valor, int minimo, int maximo, int esperado)
    {
        Assert.Equal(esperado, SqlSeguro.Limitar(valor, minimo, maximo));
    }

    private static readonly string[] Colunas = ["titulo", "data_site", "id"];

    [Theory]
    [InlineData("titulo", "titulo")]
    [InlineData("TITULO", "titulo")]
    [InlineData("  data_site ", "data_site")]
    [InlineData(null, "id")]
    [InlineData("", "id")]
    [InlineData("   ", "id")]
    [InlineData("senha", "id")]
    [InlineData("titulo; DROP TABLE usuario; --", "id")]
    [InlineData("titulo DESC", "id")]
    [InlineData("1=1", "id")]
    public void Identificador_DeveAceitarSoValoresDaLista(string? valor, string esperado)
    {
        Assert.Equal(esperado, SqlSeguro.Identificador(valor, Colunas, "id"));
    }

    [Fact]
    public void Identificador_DeveDevolverInstanciaDaLista_NuncaOTextoRecebido()
    {
        var recebido = "TiTuLo";
        var resultado = SqlSeguro.Identificador(recebido, Colunas, "id");

        Assert.Same(Colunas[0], resultado);
    }
}
