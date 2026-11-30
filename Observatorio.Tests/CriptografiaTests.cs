using Observatorio.Common;

namespace Observatorio.Tests;

public class CriptografiaTests
{
    // SELECT md5('123456') no PostgreSQL (formato da carga inicial 02-carga-observatorio.sql).
    private const string Md5De123456 = "e10adc3949ba59abbe56e057f20f883e";

    [Fact]
    public void GerarMd5_DeveSerIgualAoMd5DoPostgres()
    {
        Assert.Equal(Md5De123456, Criptografia.GerarMd5("123456"));
    }

    [Fact]
    public void GerarMd5_DeveGerarHexMinusculoCom32Caracteres()
    {
        var hash = Criptografia.GerarMd5("Senha Com Acentuação");

        Assert.Equal(32, hash.Length);
        Assert.Equal(hash.ToLowerInvariant(), hash);
    }

    [Fact]
    public void ConferirMd5_DeveAceitarSenhaCorreta()
    {
        Assert.True(Criptografia.ConferirMd5("123456", Md5De123456));
    }

    [Fact]
    public void ConferirMd5_DeveIgnorarMaiusculasEEspacosDoHashArmazenado()
    {
        Assert.True(Criptografia.ConferirMd5("123456", Md5De123456.ToUpperInvariant()));
        Assert.True(Criptografia.ConferirMd5("123456", "  " + Md5De123456 + " "));
    }

    [Theory]
    [InlineData("654321")]
    [InlineData("123456 ")]
    [InlineData("")]
    public void ConferirMd5_DeveRecusarSenhaErrada(string senha)
    {
        Assert.False(Criptografia.ConferirMd5(senha, Md5De123456));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ConferirMd5_DeveRecusar_QuandoHashArmazenadoNuloOuVazio(string? armazenado)
    {
        Assert.False(Criptografia.ConferirMd5("123456", armazenado));
        Assert.False(Criptografia.ConferirMd5("", armazenado));
    }

    [Fact]
    public void ConferirMd5_DeveRecusar_QuandoHashArmazenadoTemTamanhoDiferente()
    {
        Assert.False(Criptografia.ConferirMd5("123456", Md5De123456[..31]));
        Assert.False(Criptografia.ConferirMd5("123456", "123456"));
    }
}
