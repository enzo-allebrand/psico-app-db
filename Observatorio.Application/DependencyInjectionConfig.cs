using Microsoft.Extensions.DependencyInjection;
using Observatorio.Application.Services;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Application;

public static class DependencyInjectionConfig
{
    public static void Inject(IServiceCollection services)
    {
        services.AddTransient<ILoginService, LoginService>();
        services.AddTransient<IUsuarioService, UsuarioService>();
        services.AddTransient<IAcervoService, AcervoService>();
        services.AddTransient<IBuscaService, BuscaService>();
        services.AddTransient<ICuradoriaService, CuradoriaService>();
        services.AddTransient<ILeiService, LeiService>();
        services.AddTransient<IEstudoService, EstudoService>();
        services.AddTransient<IGestaoAuditoriaService, GestaoAuditoriaService>();
        services.AddTransient<IPermissaoAcessoService, PermissaoAcessoService>();
        services.AddTransient<ILogErroService, LogErroService>();
    }
}
