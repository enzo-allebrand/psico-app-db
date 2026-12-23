using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Observatorio.Api.Auth;
using Observatorio.Api.Erros;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Enums;
using Observatorio.Domain.Interfaces.Repositories;

namespace Observatorio.Api;

public class Startup
{
    public const long TamanhoMaximoUploadBytes = 100L * 1024 * 1024;

    // Política de rate limit usada em [EnableRateLimiting(...)] no login e no cadastro.
    public const string PoliticaLogin = "login";

    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _env;

    public Startup(IConfiguration configuration, IWebHostEnvironment env)
    {
        _configuration = configuration;
        _env = env;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.Configure<FormOptions>(options => options.MultipartBodyLengthLimit = TamanhoMaximoUploadBytes);

        // Atrás do proxy/ingress, o IP real vem em X-Forwarded-For (rate limit e log por cliente, não pelo proxy).
        // ForwardLimit = 1: usa só o IP acrescentado pelo proxy imediatamente à frente da API.
        services.Configure<ForwardedHeadersOptions>(options => Configuracao.ProxiesConfiaveis.Configurar(options, _configuration));

        // LogErroActionFilter: parâmetros da action para o log de erros + tratamento da exceção (ErroApi).
        // RenovarTokenFilter: sessão deslizante (token renovado em toda resposta autenticada).
        services.AddControllers(options =>
            {
                options.Filters.Add<LogErroActionFilter>();
                options.Filters.Add<RenovarTokenFilter>();
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var primeiroErro = context.ModelState.Values
                                           .SelectMany(v => v.Errors)
                                           .Select(e => e.ErrorMessage)
                                           .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m))
                                       ?? "Dados inválidos. Verifique os campos preenchidos.";

                    return new BadRequestObjectResult(RetornoApi.Aviso(primeiroErro));
                };
            });
        services.AddTransient<ErroApi>();

        ConfigureAuthorization(services);
        ConfigureRateLimiting(services);
        ConfigureCors(services);

        Persistence.DependencyInjectionConfig.Inject(services);
        Infrastructure.DependencyInjectionConfig.Inject(services);
        Application.DependencyInjectionConfig.Inject(services);
    }

    public void Configure(IApplicationBuilder app)
    {
        app.UseForwardedHeaders();

        // Exceção fora das actions (middleware, upload acima do limite) cai no ErrorController.
        app.UseExceptionHandler("/error");

        if (!_env.IsDevelopment())
        {
            app.UseHsts();
        }

        // Cabeçalhos de segurança em todas as respostas.
        app.Use(async (context, next) =>
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "no-referrer";
            headers["Content-Security-Policy"] = "frame-ancestors 'none'";
            await next();
        });

        app.UseRouting();
        // CORS antes do rate limiter: garante os cabeçalhos Access-Control-* também nas respostas 429.
        app.UseCors("WebClient");
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseEndpoints(endpoints => endpoints.MapControllers());
    }

    private void ConfigureAuthorization(IServiceCollection services)
    {
        var secao = _configuration.GetSection(JwtIssuerOptions.SecaoConfiguracao);
        var secret = secao["Secret"]
                     ?? throw new InvalidOperationException("Configuração 'Jwt:Secret' não definida.");

        if (Encoding.UTF8.GetByteCount(secret) < 32)
        {
            throw new InvalidOperationException("A chave 'Jwt:Secret' deve possuir pelo menos 32 bytes.");
        }

        // Repositório público: valores de exemplo (SUBSTITUA_..., troque...) são conhecidos e permitiriam forjar tokens.
        if (!_env.IsDevelopment() && (secret.Contains("SUBSTITUA", StringComparison.OrdinalIgnoreCase)
                                      || secret.Contains("troque", StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Configure uma chave real em 'Jwt:Secret' (variável de ambiente Jwt__Secret) antes de executar em produção.");
        }

        var jwtOptions = new JwtIssuerOptions
        {
            Issuer = secao["Issuer"] ?? "Observatorio.Api",
            Audience = secao["Audience"] ?? "Observatorio.Web",
            // 8h deslizantes, como o antigo cookie de autenticação.
            ValidFor = TimeSpan.FromMinutes(int.TryParse(secao["ExpirationMinutes"], out var minutos) && minutos > 0 ? minutos : 480),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)), SecurityAlgorithms.HmacSha256)
        };

        services.Configure<JwtIssuerOptions>(options =>
        {
            options.Issuer = jwtOptions.Issuer;
            options.Audience = jwtOptions.Audience;
            options.ValidFor = jwtOptions.ValidFor;
            options.SigningCredentials = jwtOptions.SigningCredentials;
        });

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Mantém "sub" e "Permissao" com os nomes originais (lidos por AuthData/policies).
                options.MapInboundClaims = false;
                options.TokenValidationParameters = jwtOptions.ParametrosValidacao();
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = ValidarPerfilDoToken,
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        await EscreverRetorno(context.Response, StatusCodes.Status401Unauthorized,
                            RetornoApi.Erro("Sessão expirada ou credenciais inválidas."));
                    },
                    OnForbidden = context => EscreverRetorno(context.Response, StatusCodes.Status403Forbidden,
                        RetornoApi.AcessoNegado("Seu perfil não tem permissão para esta funcionalidade."))
                };
            });

        services.AddAuthorization(options =>
        {
            // Endpoint sem atributo exige usuário autenticado (anônimo só com [AllowAnonymous]).
            options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            // Uma policy por perfil (claim "Permissao" = nome do enum) + combinações das telas.
            foreach (var permissao in Enum.GetValues<TipoUsuario>())
            {
                options.AddPolicy(permissao.ToString(), policy => policy.RequireClaim(JwtIssuerOptions.ClaimPermissao, permissao.ToString()));
            }

            options.AddPolicy(Politicas.GestorOuCurador, policy => policy.RequireClaim(JwtIssuerOptions.ClaimPermissao,
                nameof(TipoUsuario.Gestor), nameof(TipoUsuario.Curador)));
        });
    }

    // O token vale até expirar (e é renovado a cada resposta), mas o administrador pode trocar o perfil ou o
    // usuário ser removido: confere no banco a cada requisição autenticada. Perfil diferente = novo login.
    private static async Task ValidarPerfilDoToken(TokenValidatedContext context)
    {
        AuthData auth;
        try
        {
            auth = JwtIssuerOptions.GetAuthData(context.Principal!);
        }
        catch (Exception)
        {
            context.Fail("Token inválido.");
            return;
        }

        var usuarios = context.HttpContext.RequestServices.GetRequiredService<IUsuarioRepository>();
        var usuario = await usuarios.ObterPorIdAsync(auth.IdUsuario);
        if (usuario is null
            || !string.Equals(usuario.Perfil, PerfisUsuario.ParaPerfil(auth.Permissao), StringComparison.OrdinalIgnoreCase))
        {
            context.Fail("Perfil alterado ou usuário removido.");
        }
    }

    // Limite global por IP + política estrita para login/cadastro (anti força-bruta).
    private static void ConfigureRateLimiting(IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = (context, cancellationToken) => new ValueTask(EscreverRetorno(
                context.HttpContext.Response,
                StatusCodes.Status429TooManyRequests,
                RetornoApi.Aviso("Muitas tentativas em sequência. Aguarde um instante e tente novamente."),
                cancellationToken));

            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(Ip(httpContext), _ => JanelaPorMinuto(300)));

            options.AddPolicy(PoliticaLogin, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter($"{PoliticaLogin}:{Ip(httpContext)}", _ => JanelaPorMinuto(10)));
        });
    }

    // Origens permitidas (Observatorio.Web): "Cors:AllowedOrigins"; em dev, o localhost do Web.
    private void ConfigureCors(IServiceCollection services)
    {
        var allowedOrigins = _configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        if (allowedOrigins.Length == 0 && _env.IsDevelopment())
        {
            allowedOrigins = ["http://localhost:5180"];
        }

        services.AddCors(options =>
        {
            options.AddPolicy("WebClient", policy =>
            {
                if (allowedOrigins.Length > 0)
                {
                    policy
                        .WithOrigins(allowedOrigins)
                        .WithHeaders("Authorization", "Content-Type", "Accept")
                        .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                        // Nome do arquivo no download do PDF (Versoes/{id}/download).
                        .WithExposedHeaders("Content-Disposition");
                }
            });
        });
    }

    private static string Ip(HttpContext httpContext)
        => httpContext.Connection.RemoteIpAddress?.ToString() ?? "desconhecido";

    private static FixedWindowRateLimiterOptions JanelaPorMinuto(int limite)
        => new() { PermitLimit = limite, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 };

    private static Task EscreverRetorno(HttpResponse response, int statusCode, RetornoApi retorno, CancellationToken cancellationToken = default)
    {
        response.StatusCode = statusCode;
        response.ContentType = "application/json; charset=utf-8";
        return response.WriteAsync(JsonSerializer.Serialize(retorno), cancellationToken);
    }
}
