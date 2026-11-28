using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Observatorio.Application.Interfaces;
using Observatorio.Infra.Data;
using Observatorio.Infra.Repositories;
using Observatorio.Infra.Services;

namespace Observatorio.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddObservatorioInfra(this IServiceCollection services)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        SqlMapper.AddTypeHandler(new DapperDateTimeHandler());

        services.AddSingleton<IDbSessionFactory, NpgsqlSessionFactory>();
        services.AddSingleton<IPdfTextExtractor, PdfPigTextExtractor>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IAcervoRepository, AcervoRepository>();
        services.AddScoped<IBuscaRepository, BuscaRepository>();
        services.AddScoped<ICuradoriaRepository, CuradoriaRepository>();
        services.AddScoped<ILeiRepository, LeiRepository>();
        services.AddScoped<IEstudoRepository, EstudoRepository>();
        services.AddScoped<IGestaoAuditoriaRepository, GestaoAuditoriaRepository>();

        return services;
    }
}
