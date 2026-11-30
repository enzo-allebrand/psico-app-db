using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Api.Controllers;

// Entrega do PDF de uma versão. O front baixa com o token no header (requester.js -> GetBlob) e abre o
// arquivo por URL local (blob:), já que um link comum não enviaria o Authorization.
[Route("[controller]")]
[Authorize]
public class VersoesController : ObservatorioControllerBase
{
    private const string MensagemSemPdf = "PDF completo ainda não foi anexado para esta versão.";

    private readonly IAcervoService _service;

    public VersoesController(IAcervoService service)
    {
        _service = service;
    }

    [HttpGet("{id:int}/visualizar")]
    public async Task<IActionResult> Visualizar(int id)
    {
        var doc = await _service.ObterPdfValidoParaEntregaAsync(id);
        if (doc?.Arquivo is null)
        {
            return NotFound(RetornoApi.Aviso(MensagemSemPdf));
        }

        return File(doc.Arquivo, "application/pdf");
    }

    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id)
    {
        var doc = await _service.ObterPdfValidoParaEntregaAsync(id);
        if (doc?.Arquivo is null)
        {
            return NotFound(RetornoApi.Aviso(MensagemSemPdf));
        }

        var safeName = string.Concat(doc.PublicacaoTitulo.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_'));
        if (string.IsNullOrWhiteSpace(safeName))
        {
            safeName = $"publicacao-v{doc.NumeroVersao}";
        }

        return File(doc.Arquivo, "application/pdf", $"{safeName}-v{doc.NumeroVersao}.pdf");
    }
}
