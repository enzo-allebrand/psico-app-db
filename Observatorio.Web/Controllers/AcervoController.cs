using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Application.Interfaces;
using Observatorio.Web.Contracts;

namespace Observatorio.Web.Controllers;

[Route("api/[controller]")]
[Authorize]
public class AcervoController : ApiControllerBase
{
    private readonly IAcervoService _acervoService;

    public AcervoController(IAcervoService acervoService)
    {
        _acervoService = acervoService;
    }

    [HttpGet("dashboard")]
    public Task<IActionResult> ObterDashboard()
    {
        return ExecutarAsync(async () =>
        {
            var dashboard = await _acervoService.ObterDashboardAsync();
            return Ok(dashboard);
        });
    }

    [HttpGet("publicacoes")]
    public Task<IActionResult> ListarPublicacoes([FromQuery] int? categoriaId, [FromQuery] bool apenasSemCategoria, [FromQuery] string? filtroTitulo)
    {
        return ExecutarAsync(async () =>
        {
            var catalogo = await _acervoService.ObterCatalogoAsync(categoriaId, apenasSemCategoria, filtroTitulo);
            return Ok(catalogo);
        });
    }

    [HttpGet("publicacoes/{id:int}")]
    public Task<IActionResult> ObterDetalhe(int id, [FromQuery] int? versaoId)
    {
        return ExecutarAsync(async () =>
        {
            var detalhe = await _acervoService.ObterDetalhePublicacaoAsync(id, versaoId);
            if (detalhe is null)
            {
                return NotFound(new { erro = "Publicação não encontrada." });
            }

            return Ok(detalhe);
        });
    }

    [HttpPost("publicacoes")]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> CriarPublicacao([FromForm] CriarPublicacaoRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var (bytes, nomeArquivo) = await LerArquivoAsync(request.ArquivoPdf);
            var resultado = await _acervoService.CriarPublicacaoAsync(request.Titulo, request.Tipo, request.Endereco, request.DataSite, request.DataObra, request.FonteId, request.ObraId, request.CategoriaIds, bytes, nomeArquivo, request.ExtrairPaginas);
            return Ok(resultado);
        });
    }

    [HttpPut("publicacoes/{id:int}/categorias")]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> AtualizarCategorias(int id, [FromBody] AtualizarCategoriasRequest request)
    {
        return ExecutarAsync(async () =>
        {
            await _acervoService.AtualizarCategoriasPublicacaoAsync(id, request.CategoriaIds);
            return Ok(new { mensagem = "Categorias da publicação atualizadas." });
        });
    }

    [HttpPost("publicacoes/{id:int}/versoes")]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> RegistrarNovaVersao(int id, [FromForm] NovaVersaoRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var (bytes, nomeArquivo) = await LerArquivoAsync(request.ArquivoPdf);
            var resultado = await _acervoService.RegistrarNovaVersaoAsync(id, request.DataPublicacao, request.DataConferencia, bytes, nomeArquivo, request.ExtrairPaginas);
            return Ok(resultado);
        });
    }

    [HttpPost("publicacoes/{id:int}/versoes/{versaoId:int}/pdf")]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> AnexarPdfVersao(int id, int versaoId, [FromForm] AnexarPdfRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var (bytes, nomeArquivo) = await LerArquivoAsync(request.ArquivoPdf);
            var resultado = await _acervoService.AnexarPdfVersaoAsync(versaoId, request.DataConferencia, bytes, nomeArquivo, request.ExtrairPaginas);
            return Ok(resultado);
        });
    }

    [HttpDelete("publicacoes/{id:int}/versoes/{versaoId:int}")]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> ExcluirVersao(int id, int versaoId)
    {
        return ExecutarAsync(async () =>
        {
            await _acervoService.TentarExcluirVersaoAsync(versaoId);
            return Ok(new { mensagem = "Versão removida." });
        });
    }

    [HttpPost("publicacoes/{id:int}/paginas")]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> AdicionarPagina(int id, [FromBody] AdicionarPaginaRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var paginaId = await _acervoService.AdicionarPaginaAsync(request.VersaoId, request.NumeroArquivo, request.NumeroImpresso, request.Texto);
            return Ok(new { id = paginaId, mensagem = "Página indexada com sucesso." });
        });
    }

    [HttpPost("fontes")]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> CriarFonte([FromBody] CriarFonteRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var id = await _acervoService.CriarFonteAsync(request.Nome, request.Tipo, request.Endereco);
            return Ok(new { id, mensagem = $"Fonte '{request.Nome}' cadastrada com sucesso." });
        });
    }

    [HttpPost("categorias")]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> CriarCategoria([FromBody] CriarCategoriaRequest request)
    {
        return ExecutarAsync(async () =>
        {
            var id = await _acervoService.CriarCategoriaAsync(request.Nome, request.Descricao);
            return Ok(new { id, mensagem = $"Categoria '{request.Nome}' cadastrada." });
        });
    }

    [HttpPost("vinculos")]
    [Authorize(Roles = "curador")]
    public Task<IActionResult> CriarVinculo([FromBody] CriarVinculoRequest request)
    {
        return ExecutarAsync(async () =>
        {
            await _acervoService.CriarVinculoEdicaoAsync(request.PublicacaoAntigaId, request.PublicacaoRecenteId);
            return Ok(new { mensagem = "Vínculo entre edições cadastrado com sucesso." });
        });
    }
}
