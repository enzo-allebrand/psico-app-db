using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Persistence.Data;
using Observatorio.Persistence.Repositories;

namespace Observatorio.Persistence;

public static class DependencyInjectionConfig
{
    public static void Inject(IServiceCollection services)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        SqlMapper.AddTypeHandler(new DapperDateTimeHandler());

        services.AddSingleton<IDbSessionFactory, NpgsqlSessionFactory>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IAcervoRepository, AcervoRepository>();
        services.AddScoped<IBuscaRepository, BuscaRepository>();
        services.AddScoped<ICuradoriaRepository, CuradoriaRepository>();
        services.AddScoped<ILeiRepository, LeiRepository>();
        services.AddScoped<IEstudoRepository, EstudoRepository>();
        services.AddScoped<IGestaoAuditoriaRepository, GestaoAuditoriaRepository>();
    }
}
