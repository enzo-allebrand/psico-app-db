using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Observatorio.Common;

namespace Observatorio.Api.Erros;

// Filtro global: guarda os parâmetros da action para o log de erros e trata a exceção que sair da action
// (as actions não têm try/catch: leem auth/IP, chamam o service e devolvem o RetornoApi).
public class LogErroActionFilter : IAsyncActionFilter
{
    public const string ChaveParametros = "LogErro.Parametros";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        context.HttpContext.Items[ChaveParametros] = Parametros(context);

        var executado = await next();

        if (executado.Exception is not null && !executado.ExceptionHandled)
        {
            var erroApi = context.HttpContext.RequestServices.GetRequiredService<ErroApi>();
            executado.Result = erroApi.Tratar(executado.Exception, context.HttpContext);
            executado.ExceptionHandled = true;
        }
    }

    private static IDictionary<string, object?> Parametros(ActionExecutingContext context)
    {
        var naoLogar = context.ActionDescriptor.Parameters
            .OfType<ControllerParameterDescriptor>()
            .Where(x => x.ParameterInfo.IsDefined(typeof(NaoLogarAttribute), inherit: true))
            .Select(x => x.Name)
            .ToHashSet();

        return context.ActionArguments
            .Where(x => !naoLogar.Contains(x.Key))
            .ToDictionary(x => x.Key, x => x.Value is IFormFile arquivo
                ? $"arquivo {arquivo.FileName} ({arquivo.Length} bytes)"
                : x.Value);
    }
}
