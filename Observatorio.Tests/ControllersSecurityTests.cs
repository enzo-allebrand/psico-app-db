using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Observatorio.Api;
using Observatorio.Api.Auth;
using Observatorio.Api.Controllers;
using Observatorio.Domain.Enums;

namespace Observatorio.Tests;

// Varre por reflexão as controllers do Observatorio.Api: nenhuma action pode ficar anônima por engano e as
// funcionalidades restritas usam as policies certas (mesmas regras dos antigos [Authorize(Roles = ...)]).
public class ControllersSecurityTests
{
    private static readonly Assembly ApiAssembly = typeof(Startup).Assembly;

    private static readonly HashSet<string> AnonimasPermitidas =
    [
        "AuthController.Login",
        "AuthController.Cadastro",
        "GestaoController.Health",
        "ErrorController.Handle"
    ];

    // Antes: [Authorize(Roles = "curador")] em Observatorio.Web/Controllers.
    private static readonly HashSet<string> SomenteCurador =
    [
        "AcervoController.CriarPublicacao",
        "AcervoController.AtualizarCategorias",
        "AcervoController.RegistrarNovaVersao",
        "AcervoController.AnexarPdfVersao",
        "AcervoController.ExcluirVersao",
        "AcervoController.AdicionarPagina",
        "AcervoController.CriarFonte",
        "AcervoController.CriarCategoria",
        "AcervoController.CriarVinculo",
        "CuradoriaController.ObterPainel",
        "CuradoriaController.CriarClassificacao",
        "CuradoriaController.Homologar",
        "CuradoriaController.ExcluirClassificacao",
        "CuradoriaController.CriarEixo",
        "LeisController.CriarLei",
        "LeisController.AtualizarVigencia"
    ];

    // Manutenção de usuários (perfis): só o administrador.
    private static readonly HashSet<string> SomenteAdministrador =
    [
        "UsuariosController.Listar",
        "UsuariosController.AlterarPerfil"
    ];

    // Antes: [Authorize(Roles = "gestor,curador")].
    private static readonly HashSet<string> GestorOuCurador =
    [
        "GestaoController.ObterMetricas",
        "GestaoController.Expurgar",
        "GestaoController.ListarAuditoria"
    ];

    public static IEnumerable<Type> Controllers()
        => ApiAssembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false, IsPublic: true } && typeof(ControllerBase).IsAssignableFrom(t));

    private static IEnumerable<(Type Controller, MethodInfo Action)> Actions()
        => Controllers().SelectMany(c => c
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName && !m.IsDefined(typeof(NonActionAttribute), true))
            .Select(m => (c, m)));

    private static string Nome(Type controller, MethodInfo action) => $"{controller.Name}.{action.Name}";

    private static bool EhAnonima(Type controller, MethodInfo action)
        => action.IsDefined(typeof(AllowAnonymousAttribute), true) || controller.IsDefined(typeof(AllowAnonymousAttribute), true);

    private static List<AuthorizeAttribute> Authorizes(Type controller, MethodInfo action)
        => controller.GetCustomAttributes<AuthorizeAttribute>(true)
            .Concat(action.GetCustomAttributes<AuthorizeAttribute>(true))
            .ToList();

    private static HashSet<string> Policies(Type controller, MethodInfo action)
        => Authorizes(controller, action)
            .Where(a => !string.IsNullOrEmpty(a.Policy))
            .Select(a => a.Policy!)
            .ToHashSet();

    [Fact]
    public void DeveEncontrarAsControllersDaApi()
    {
        var nomes = Controllers().Select(c => c.Name).ToHashSet();

        Assert.Superset(new HashSet<string>
        {
            "AcervoController", "AcessoController", "AuthController", "BuscaController", "CuradoriaController",
            "ErrorController", "EstudoController", "GestaoController", "LeisController", "VersoesController"
        }, nomes);
        Assert.True(Actions().Count() >= 40, "Poucas actions encontradas: a varredura por reflexão pode estar quebrada.");
    }

    [Fact]
    public void Controllers_DevemDerivarDaBase_ExcetoErrorController()
    {
        var foraDaBase = Controllers()
            .Where(c => c != typeof(ErrorController) && !typeof(ObservatorioControllerBase).IsAssignableFrom(c))
            .Select(c => c.Name)
            .ToList();

        Assert.Empty(foraDaBase);
    }

    [Fact]
    public void TodaAction_DeveTerAuthorizeOuAllowAnonymousExplicito()
    {
        var semAtributo = Actions()
            .Where(x => !EhAnonima(x.Controller, x.Action) && Authorizes(x.Controller, x.Action).Count == 0)
            .Select(x => Nome(x.Controller, x.Action))
            .ToList();

        Assert.Empty(semAtributo);
    }

    [Fact]
    public void SoAsActionsPrevistasPodemSerAnonimas()
    {
        var anonimas = Actions()
            .Where(x => EhAnonima(x.Controller, x.Action))
            .Select(x => Nome(x.Controller, x.Action))
            .ToHashSet();

        Assert.Equal(AnonimasPermitidas.OrderBy(x => x), anonimas.OrderBy(x => x));
    }

    [Fact]
    public void ActionsDeCuradoria_DevemExigirPolicyCurador()
    {
        var erradas = Actions()
            .Where(x => SomenteCurador.Contains(Nome(x.Controller, x.Action)))
            .Where(x => EhAnonima(x.Controller, x.Action) || !Policies(x.Controller, x.Action).SetEquals([Politicas.Curador]))
            .Select(x => Nome(x.Controller, x.Action))
            .ToList();

        Assert.Empty(erradas);
        Assert.Equal(SomenteCurador.Count, Actions().Count(x => SomenteCurador.Contains(Nome(x.Controller, x.Action))));
    }

    [Fact]
    public void ActionsDeUsuarios_DevemExigirPolicyAdministrador()
    {
        var erradas = Actions()
            .Where(x => SomenteAdministrador.Contains(Nome(x.Controller, x.Action)))
            .Where(x => EhAnonima(x.Controller, x.Action) || !Policies(x.Controller, x.Action).SetEquals([Politicas.Administrador]))
            .Select(x => Nome(x.Controller, x.Action))
            .ToList();

        Assert.Empty(erradas);
        Assert.Equal(SomenteAdministrador.Count, Actions().Count(x => SomenteAdministrador.Contains(Nome(x.Controller, x.Action))));
    }

    [Fact]
    public void ActionsDeGestao_DevemExigirPolicyGestorOuCurador()
    {
        var erradas = Actions()
            .Where(x => GestorOuCurador.Contains(Nome(x.Controller, x.Action)))
            .Where(x => EhAnonima(x.Controller, x.Action) || !Policies(x.Controller, x.Action).SetEquals([Politicas.GestorOuCurador]))
            .Select(x => Nome(x.Controller, x.Action))
            .ToList();

        Assert.Empty(erradas);
        Assert.Equal(GestorOuCurador.Count, Actions().Count(x => GestorOuCurador.Contains(Nome(x.Controller, x.Action))));
    }

    [Fact]
    public void DemaisActions_NaoDevemTerPolicyDePerfil()
    {
        // Endpoint novo com policy precisa entrar nas listas acima (e ser revisado).
        var inesperadas = Actions()
            .Where(x => !EhAnonima(x.Controller, x.Action))
            .Where(x => !SomenteCurador.Contains(Nome(x.Controller, x.Action)) && !GestorOuCurador.Contains(Nome(x.Controller, x.Action))
                        && !SomenteAdministrador.Contains(Nome(x.Controller, x.Action)))
            .Where(x => Policies(x.Controller, x.Action).Count > 0)
            .Select(x => $"{Nome(x.Controller, x.Action)} [{string.Join(",", Policies(x.Controller, x.Action))}]")
            .ToList();

        Assert.Empty(inesperadas);
    }

    [Fact]
    public void NenhumaAction_DeveUsarRoles()
    {
        // O JWT não tem claim de role (MapInboundClaims = false; o perfil vai em "Permissao"):
        // [Authorize(Roles = ...)] negaria todo mundo ou daria falsa sensação de proteção.
        var comRoles = Actions()
            .Where(x => Authorizes(x.Controller, x.Action).Any(a => !string.IsNullOrEmpty(a.Roles)))
            .Select(x => Nome(x.Controller, x.Action))
            .ToList();

        Assert.Empty(comRoles);
    }

    [Theory]
    [InlineData("Login")]
    [InlineData("Cadastro")]
    public void LoginECadastro_DevemTerRateLimitDeLogin(string action)
    {
        var metodo = typeof(AuthController).GetMethod(action)!;

        var atributo = metodo.GetCustomAttribute<EnableRateLimitingAttribute>(true)
                       ?? typeof(AuthController).GetCustomAttribute<EnableRateLimitingAttribute>(true);

        Assert.NotNull(atributo);
        Assert.Equal(Startup.PoliticaLogin, atributo.PolicyName);
        Assert.False(metodo.IsDefined(typeof(DisableRateLimitingAttribute), true));
    }

    // ---- Policies registradas no Startup (valida as regras de verdade, não só o nome) ----

    private static IServiceProvider MontarServicos()
    {
        var configuracao = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = JwtIssuerOptionsTests.Segredo,
                ["ConnectionStrings:DbConnection"] = "Host=localhost;Database=teste;Username=teste;Password=teste"
            })
            .Build();

        var env = Substitute.For<IWebHostEnvironment>();
        env.EnvironmentName.Returns(Environments.Production);
        env.ApplicationName.Returns("Observatorio.Api");

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuracao);
        services.AddSingleton(env);
        new Startup(configuracao, env).ConfigureServices(services);
        return services.BuildServiceProvider();
    }

    private static ClaimsPrincipal Usuario(TipoUsuario? tipo)
    {
        if (tipo is null)
        {
            return new ClaimsPrincipal(new ClaimsIdentity());
        }

        return new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim("sub", $"1.{(int)tipo}"),
            new Claim(JwtIssuerOptions.ClaimPermissao, tipo.ToString()!)
        ], "Bearer"));
    }

    [Theory]
    [InlineData(Politicas.Curador, TipoUsuario.Curador, true)]
    [InlineData(Politicas.Curador, TipoUsuario.Gestor, false)]
    [InlineData(Politicas.Curador, TipoUsuario.Profissional, false)]
    [InlineData(Politicas.Curador, TipoUsuario.Estudante, false)]
    [InlineData(Politicas.Curador, null, false)]
    [InlineData(Politicas.GestorOuCurador, TipoUsuario.Gestor, true)]
    [InlineData(Politicas.GestorOuCurador, TipoUsuario.Curador, true)]
    [InlineData(Politicas.GestorOuCurador, TipoUsuario.Profissional, false)]
    [InlineData(Politicas.GestorOuCurador, TipoUsuario.Estudante, false)]
    [InlineData(Politicas.GestorOuCurador, null, false)]
    public async Task PoliciesDoStartup_DevemLiberarSoOsPerfisCertos(string policy, TipoUsuario? tipo, bool esperado)
    {
        var autorizacao = MontarServicos().GetRequiredService<IAuthorizationService>();

        var resultado = await autorizacao.AuthorizeAsync(Usuario(tipo), null, policy);

        Assert.Equal(esperado, resultado.Succeeded);
    }

    [Fact]
    public async Task FallbackPolicy_DeveExigirUsuarioAutenticado()
    {
        var servicos = MontarServicos();
        var opcoes = servicos.GetRequiredService<IOptions<AuthorizationOptions>>().Value;
        var autorizacao = servicos.GetRequiredService<IAuthorizationService>();

        Assert.NotNull(opcoes.FallbackPolicy);
        Assert.Contains(opcoes.FallbackPolicy.Requirements, r => r is DenyAnonymousAuthorizationRequirement);
        Assert.False((await autorizacao.AuthorizeAsync(Usuario(null), null, opcoes.FallbackPolicy)).Succeeded);
        Assert.True((await autorizacao.AuthorizeAsync(Usuario(TipoUsuario.Estudante), null, opcoes.FallbackPolicy)).Succeeded);
    }

    [Fact]
    public void PoliciesUsadasNasControllers_DevemExistirNoStartup()
    {
        var opcoes = MontarServicos().GetRequiredService<IOptions<AuthorizationOptions>>().Value;

        var usadas = Actions().SelectMany(x => Policies(x.Controller, x.Action)).ToHashSet();

        Assert.NotEmpty(usadas);
        Assert.All(usadas, p => Assert.NotNull(opcoes.GetPolicy(p)));
    }
}
