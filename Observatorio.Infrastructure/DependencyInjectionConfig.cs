using Microsoft.Extensions.DependencyInjection;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Infrastructure.Services;

namespace Observatorio.Infrastructure;

public static class DependencyInjectionConfig
{
    public static void Inject(IServiceCollection services)
    {
        services.AddSingleton<IPdfTextExtractor, PdfPigTextExtractor>();
    }
}
