using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Observatorio.Api.Auth;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Enums;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Tests;

public class JwtIssuerOptionsTests
{
    internal const string Segredo = "chave-de-testes-do-observatorio-com-mais-de-64-bytes-0123456789abcdef";

    internal static SymmetricSecurityKey Chave(string segredo = Segredo)
        => new(Encoding.UTF8.GetBytes(segredo));

    internal static JwtIssuerOptions CriarOpcoes(string segredo = Segredo, string? issuer = null, string? audience = null)
    {
        var opcoes = new JwtIssuerOptions
        {
            SigningCredentials = new SigningCredentials(Chave(segredo), SecurityAlgorithms.HmacSha256)
        };
        if (issuer is not null)
        {
            opcoes.Issuer = issuer;
        }
        if (audience is not null)
        {
            opcoes.Audience = audience;
        }
        return opcoes;
    }

    private readonly JwtIssuerOptions _opcoes = CriarOpcoes();

    [Theory]
    [InlineData(TipoUsuario.Profissional)]
    [InlineData(TipoUsuario.Curador)]
    [InlineData(TipoUsuario.Gestor)]
    [InlineData(TipoUsuario.Estudante)]
    public void Token_DeveFazerIdaEVoltaComGetAuthData(TipoUsuario tipo)
    {
        var token = _opcoes.Token(new AuthData(42, tipo));

        var auth = _opcoes.GetAuthData("Bearer " + token);

        Assert.Equal(42, auth.IdUsuario);
        Assert.Equal(tipo, auth.Permissao);
    }

    [Fact]
    public void GetAuthData_DeveAceitarTokenSemPrefixoBearer()
    {
        var token = _opcoes.Token(new AuthData(5, TipoUsuario.Gestor));

        Assert.Equal(5, _opcoes.GetAuthData(token).IdUsuario);
        Assert.Equal(5, _opcoes.GetAuthData("bearer " + token).IdUsuario);
    }

    [Fact]
    public void Token_DeveConterClaimsSubEPermissao()
    {
        var token = _opcoes.Token(new AuthData(42, TipoUsuario.Curador));

        var jwt = new JwtSecurityTokenHandler { MapInboundClaims = false }.ReadJwtToken(token);

        Assert.Equal("42.2", jwt.Subject);
        Assert.Equal($"42.{(int)TipoUsuario.Curador}", jwt.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal("Curador", jwt.Claims.Single(c => c.Type == JwtIssuerOptions.ClaimPermissao).Value);
        Assert.Equal(nameof(TipoUsuario.Curador), jwt.Claims.Single(c => c.Type == "Permissao").Value);
        Assert.Equal(SecurityAlgorithms.HmacSha256, jwt.Header.Alg);
        Assert.Equal(_opcoes.Issuer, jwt.Issuer);
        Assert.Contains(_opcoes.Audience, jwt.Audiences);
        Assert.False(string.IsNullOrEmpty(jwt.Id));
        Assert.InRange(jwt.ValidTo, DateTime.UtcNow.AddHours(8).AddMinutes(-1), DateTime.UtcNow.AddHours(8).AddMinutes(1));
    }

    [Fact]
    public void Token_NaoDeveLevarDadosPessoais()
    {
        var token = _opcoes.Token(new AuthData(42, TipoUsuario.Curador));
        var jwt = new JwtSecurityTokenHandler { MapInboundClaims = false }.ReadJwtToken(token);

        var tipos = jwt.Claims.Select(c => c.Type).ToHashSet();
        Assert.Subset(new HashSet<string> { "sub", "jti", "iat", "nbf", "exp", "iss", "aud", "Permissao" }, tipos);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Bearer ")]
    [InlineData("Bearer abc.def.ghi")]
    [InlineData("nao-e-um-jwt")]
    public void GetAuthData_DeveRecusar_QuandoHeaderAusenteOuMalformado(string? header)
    {
        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData(header));
    }

    [Fact]
    public void GetAuthData_DeveRecusar_QuandoAssinadoComOutraChave()
    {
        var outra = CriarOpcoes("outra-chave-secreta-tambem-com-mais-de-64-bytes-0123456789abcdefghij");
        var token = outra.Token(new AuthData(1, TipoUsuario.Curador));

        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData("Bearer " + token));
    }

    [Fact]
    public void GetAuthData_DeveRecusar_QuandoPayloadAdulterado()
    {
        var token = _opcoes.Token(new AuthData(1, TipoUsuario.Estudante));
        var partes = token.Split('.');

        // Troca o payload por outro com sub de curador, mantendo a assinatura original.
        var payload = Encoding.UTF8.GetString(Base64UrlEncoder.DecodeBytes(partes[1]))
            .Replace("\"1.4\"", "\"1.2\"")
            .Replace("\"Estudante\"", "\"Curador\"");
        Assert.Contains("\"1.2\"", payload);
        var adulterado = $"{partes[0]}.{Base64UrlEncoder.Encode(payload)}.{partes[2]}";

        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData("Bearer " + adulterado));
    }

    [Fact]
    public void GetAuthData_DeveRecusar_QuandoAssinaturaRemovida()
    {
        var token = _opcoes.Token(new AuthData(1, TipoUsuario.Curador));
        var semAssinatura = token[..(token.LastIndexOf('.') + 1)];

        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData("Bearer " + semAssinatura));
    }

    [Fact]
    public void GetAuthData_DeveRecusar_QuandoAlgNone()
    {
        var agora = DateTimeOffset.UtcNow;
        var header = Base64UrlEncoder.Encode("{\"alg\":\"none\",\"typ\":\"JWT\"}");
        var payload = Base64UrlEncoder.Encode(
            "{\"sub\":\"1.2\",\"Permissao\":\"Curador\"," +
            $"\"iss\":\"{_opcoes.Issuer}\",\"aud\":\"{_opcoes.Audience}\"," +
            $"\"nbf\":{agora.AddMinutes(-1).ToUnixTimeSeconds()},\"exp\":{agora.AddHours(1).ToUnixTimeSeconds()}}}");

        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData($"Bearer {header}.{payload}."));
    }

    [Fact]
    public void GetAuthData_DeveRecusar_QuandoAlgoritmoDiferenteDeHs256()
    {
        var token = EmitirManual(SecurityAlgorithms.HmacSha512, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddHours(1));

        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData("Bearer " + token));
    }

    [Fact]
    public void GetAuthData_DeveAceitarTokenManualValido_ControleDoEmitirManual()
    {
        var token = EmitirManual(SecurityAlgorithms.HmacSha256, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddHours(1));

        Assert.Equal(1, _opcoes.GetAuthData("Bearer " + token).IdUsuario);
    }

    [Fact]
    public void GetAuthData_DeveRecusar_QuandoExpirado()
    {
        var token = EmitirManual(SecurityAlgorithms.HmacSha256, DateTime.UtcNow.AddHours(-3), DateTime.UtcNow.AddHours(-2));

        var ex = Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData("Bearer " + token));
        Assert.Contains("expirada", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void GetAuthData_DeveRecusar_QuandoAindaNaoValido()
    {
        var token = EmitirManual(SecurityAlgorithms.HmacSha256, DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2));

        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData("Bearer " + token));
    }

    [Fact]
    public void GetAuthData_DeveRecusar_QuandoSemExpiracao()
    {
        var handler = new JwtSecurityTokenHandler();
        var token = handler.WriteToken(new JwtSecurityToken(
            _opcoes.Issuer, _opcoes.Audience,
            [new Claim("sub", "1.2"), new Claim("Permissao", "Curador")],
            notBefore: null, expires: null,
            signingCredentials: _opcoes.SigningCredentials));

        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData("Bearer " + token));
    }

    [Fact]
    public void GetAuthData_DeveRecusar_QuandoIssuerDiferente()
    {
        var token = CriarOpcoes(issuer: "Outro.Emissor").Token(new AuthData(1, TipoUsuario.Curador));

        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData("Bearer " + token));
    }

    [Fact]
    public void GetAuthData_DeveRecusar_QuandoAudienceDiferente()
    {
        var token = CriarOpcoes(audience: "Outro.Cliente").Token(new AuthData(1, TipoUsuario.Curador));

        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData("Bearer " + token));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("0.2")]
    [InlineData("1.99")]
    public void GetAuthData_DeveRecusar_QuandoTokenValidoMasSubInvalido(string sub)
    {
        var token = EmitirManual(SecurityAlgorithms.HmacSha256, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddHours(1), sub);

        Assert.Throws<NaoAutenticadoException>(() => _opcoes.GetAuthData("Bearer " + token));
    }

    [Fact]
    public void ParametrosValidacao_DeveExigirTudo()
    {
        var p = _opcoes.ParametrosValidacao();

        Assert.True(p.ValidateIssuer);
        Assert.True(p.ValidateAudience);
        Assert.True(p.ValidateIssuerSigningKey);
        Assert.True(p.ValidateLifetime);
        Assert.True(p.RequireExpirationTime);
        Assert.True(p.RequireSignedTokens);
        Assert.Equal([SecurityAlgorithms.HmacSha256], p.ValidAlgorithms);
    }

    [Fact]
    public void GetAuthDataPrincipal_DeveLerSub()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", "8.3")], "Bearer"));

        var auth = JwtIssuerOptions.GetAuthData(principal);

        Assert.Equal(8, auth.IdUsuario);
        Assert.Equal(TipoUsuario.Gestor, auth.Permissao);
        Assert.Throws<NaoAutenticadoException>(() => JwtIssuerOptions.GetAuthData(new ClaimsPrincipal(new ClaimsIdentity())));
    }

    private string EmitirManual(string algoritmo, DateTime notBefore, DateTime expires, string sub = "1.2")
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt = new JwtSecurityToken(
            _opcoes.Issuer,
            _opcoes.Audience,
            [new Claim("sub", sub), new Claim("Permissao", "Curador")],
            notBefore: notBefore,
            expires: expires,
            signingCredentials: new SigningCredentials(Chave(), algoritmo));
        return handler.WriteToken(jwt);
    }
}
