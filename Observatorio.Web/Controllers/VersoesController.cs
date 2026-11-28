using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Application.Interfaces;

namespace Observatorio.Web.Controllers;

[Route("[controller]")]
[Authorize]
public class VersoesController : ApiControllerBase
{
    private readonly IAcervoService _acervoService;

    public VersoesController(IAcervoService acervoService)
    {
        _acervoService = acervoService;
    }

    [HttpGet("{id:int}/visualizar")]
    public async Task<IActionResult> Visualizar(int id)
    {
        var doc = await _acervoService.ObterPdfValidoParaEntregaAsync(id);
        if (doc?.Arquivo is null)
        {
            return NotFound("PDF completo ainda não foi anexado para esta versão.");
        }

        return File(doc.Arquivo, "application/pdf");
    }

    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id)
    {
        var doc = await _acervoService.ObterPdfValidoParaEntregaAsync(id);
        if (doc?.Arquivo is null)
        {
            return NotFound("PDF completo ainda não foi anexado para esta versão.");
        }

        var safeName = string.Concat(doc.PublicacaoTitulo.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_'));
        if (string.IsNullOrWhiteSpace(safeName))
        {
            safeName = $"publicacao-v{doc.NumeroVersao}";
        }

        return File(doc.Arquivo, "application/pdf", $"{safeName}-v{doc.NumeroVersao}.pdf");
    }
}
