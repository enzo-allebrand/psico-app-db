using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Observatorio.Api.Auth;
using Observatorio.Api.Erros;
using Observatorio.Domain.DTO.Auth;

namespace Observatorio.Api.Controllers;

// Base das controllers. A action só lê o auth/IP, chama o service e monta a resposta (RetornoApi); regra
// de negócio fica no service. Exceção que sai da action é tratada pelo LogErroActionFilter (ErroApi).
[ApiController]
public abstract class ObservatorioControllerBase : ControllerBase
{
    // Usuário do token validado. Sem token válido: NaoAutenticadoException (401).
    protected AuthData ObterAuth()
        => JwtOptions.GetAuthData(Request.Headers.Authorization.ToString());

    protected string? ObterIp()
        => HttpContext.Connection.RemoteIpAddress?.ToString();

    protected ObjectResult TratarErro(Exception e)
        => HttpContext.RequestServices.GetRequiredService<ErroApi>().Tratar(e, HttpContext);

    protected JwtIssuerOptions JwtOptions
        => HttpContext.RequestServices.GetRequiredService<IOptions<JwtIssuerOptions>>().Value;

    protected static async Task<(byte[]? Bytes, string? NomeArquivo)> LerArquivoAsync(IFormFile? arquivo)
    {
        if (arquivo is null || arquivo.Length == 0)
        {
            return (null, null);
        }

        await using var ms = new MemoryStream();
        await arquivo.CopyToAsync(ms);
        return (ms.ToArray(), arquivo.FileName);
    }
}
