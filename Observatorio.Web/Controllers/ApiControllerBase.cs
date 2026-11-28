using Microsoft.AspNetCore.Mvc;
using Observatorio.Web.Security;

namespace Observatorio.Web.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected async Task<IActionResult> ExecutarAsync(Func<Task<IActionResult>> acao)
    {
        try
        {
            return await acao();
        }
        catch (Exception ex)
        {
            return BadRequest(new { erro = DatabaseErrorTranslator.Traduzir(ex) });
        }
    }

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
