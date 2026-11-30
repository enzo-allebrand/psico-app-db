using Observatorio.Application.Services;
using Observatorio.Common;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Enums;

namespace Observatorio.Tests;

public class CatalogoTelasTests
{
    [Theory]
    [InlineData("/Curadoria", "/curadoria")]
    [InlineData("/curadoria/", "/curadoria")]
    [InlineData("  /CURADORIA  ", "/curadoria")]
    [InlineData("/Curadoria?filtro=IA#topo", "/curadoria")]
    [InlineData("/Gestao#metricas", "/gestao")]
    [InlineData("/PublicacaoDetalhe/3", "/publicacaodetalhe")]
    [InlineData("/PublicacaoDetalhe/3?versaoId=2", "/publicacaodetalhe")]
    [InlineData("curadoria", "/curadoria")]
    [InlineData("/%43uradoria", "/curadoria")]
    [InlineData("/%63uradoria/", "/curadoria")]
    [InlineData("/", "/")]
    [InlineData("/?x=1", "/")]
    public void Normalizar_DeveDevolverPrimeiroSegmentoEmMinusculas(string url, string esperado)
    {
        Assert.Equal(esperado, CatalogoTelas.Normalizar(url));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("https://evil.example/curadoria")]
    [InlineData("http://localhost:5180/Curadoria")]
    [InlineData("//evil.example/curadoria")]
    [InlineData("javascript://alert(1)")]
    public void Normalizar_DeveDevolverNull_QuandoVazioOuUrlAbsoluta(string? url)
    {
        Assert.Null(CatalogoTelas.Normalizar(url));
    }

    [Theory]
    [InlineData("curador", "/Curadoria", true)]
    [InlineData("gestor", "/Curadoria", false)]
    [InlineData("profissional", "/Curadoria", false)]
    [InlineData("estudante", "/curadoria/", false)]
    [InlineData("gestor", "/Gestao", true)]
    [InlineData("curador", "/Gestao", true)]
    [InlineData("profissional", "/Gestao", false)]
    [InlineData("estudante", "/Gestao", false)]
    [InlineData("gestor", "/Auditoria", true)]
    [InlineData("curador", "/Auditoria", true)]
    [InlineData("profissional", "/Auditoria?tabela=x", false)]
    [InlineData("estudante", "/Auditoria", false)]
    [InlineData("estudante", "/PublicacaoDetalhe/3", true)]
    [InlineData("profissional", "/Busca", true)]
    [InlineData("estudante", "/", true)]
    [InlineData("CURADOR", "/curadoria", true)]
    public void PodeAcessar_DeveRespeitarPerfisDasTelasRestritas(string perfil, string url, bool esperado)
    {
        Assert.Equal(esperado, CatalogoTelas.PodeAcessar(perfil, url));
    }

    [Theory]
    [InlineData("curador", "https://evil.example/Curadoria")]
    [InlineData("curador", "//evil.example/Busca")]
    [InlineData("gestor", "http://localhost/Gestao")]
    [InlineData("curador", null)]
    [InlineData("curador", "")]
    public void PodeAcessar_DeveNegar_QuandoUrlAbsolutaOuVazia(string perfil, string? url)
    {
        Assert.False(CatalogoTelas.PodeAcessar(perfil, url));
    }

    [Fact]
    public void TelasAnonimas_DevemConterLoginECadastro()
    {
        Assert.Contains("/login", CatalogoTelas.TelasAnonimas);
        Assert.Contains("/cadastro", CatalogoTelas.TelasAnonimas);
        Assert.DoesNotContain("/curadoria", CatalogoTelas.TelasAnonimas);
        Assert.DoesNotContain("/gestao", CatalogoTelas.TelasAnonimas);
    }

    [Theory]
    [InlineData(TipoUsuario.Curador, "/Curadoria", true)]
    [InlineData(TipoUsuario.Gestor, "/Curadoria", false)]
    [InlineData(TipoUsuario.Gestor, "/Auditoria", true)]
    [InlineData(TipoUsuario.Profissional, "/Gestao", false)]
    [InlineData(TipoUsuario.Estudante, "/PublicacaoDetalhe/3", true)]
    public void PermissaoAcessoService_DeveUsarPerfilDoAuthData(TipoUsuario tipo, string url, bool esperado)
    {
        var service = new PermissaoAcessoService();

        Assert.Equal(esperado, service.PodeAcessarTela(new AuthData(1, tipo), url));
    }
}
