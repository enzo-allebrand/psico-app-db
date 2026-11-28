using Observatorio.Application.Interfaces;
using Observatorio.Application.Services;
using Observatorio.Infra;
using Observatorio.Web.Security;

namespace Observatorio.Web;

public static class DependencyInjection
{
    public static IServiceCollection RegistrarServicos(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddObservatorioInfra();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAcervoService, AcervoService>();
        services.AddScoped<IBuscaService, BuscaService>();
        services.AddScoped<ICuradoriaService, CuradoriaService>();
        services.AddScoped<ILeiService, LeiService>();
        services.AddScoped<IEstudoService, EstudoService>();
        services.AddScoped<IGestaoAuditoriaService, GestaoAuditoriaService>();

        services.AddScoped<ICurrentUserAccessor, CurrentUserAccessor>();

        return services;
    }
}
