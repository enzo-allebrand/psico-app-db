using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Observatorio.Api.Auth;
using Observatorio.Api.Requests;
using Observatorio.Domain.DTO;
using Observatorio.Domain.DTO.Requests;
using Observatorio.Domain.Interfaces.Application;

namespace Observatorio.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class AcervoController : ObservatorioControllerBase
{
    private readonly IAcervoService _service;

    public AcervoController(IAcervoService service)
    {
        _service = service;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<RetornoApi>> ObterDashboard()
        => Ok(RetornoApi.Sucesso(await _service.ObterDashboardAsync()));

    [HttpGet("publicacoes")]
    public async Task<ActionResult<RetornoApi>> ListarPublicacoes([FromQuery] int? categoriaId, [FromQuery] bool apenasSemCategoria, [FromQuery] string? filtroTitulo)
        => Ok(RetornoApi.Sucesso(await _service.ObterCatalogoAsync(categoriaId, apenasSemCategoria, filtroTitulo)));

    [HttpGet("publicacoes/{id:int}")]
    public async Task<ActionResult<RetornoApi>> ObterDetalhe(int id, [FromQuery] int? versaoId)
    {
        var detalhe = await _service.ObterDetalhePublicacaoAsync(id, versaoId);
        return detalhe is null
            ? NotFound(RetornoApi.Aviso("Publicação não encontrada."))
            : Ok(RetornoApi.Sucesso(detalhe));
    }

    [HttpPost("publicacoes")]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> CriarPublicacao([FromForm] CriarPublicacaoRequest request)
    {
        var (bytes, nomeArquivo) = await LerArquivoAsync(request.ArquivoPdf);
        var resultado = await _service.CriarPublicacaoAsync(request.Titulo, request.Tipo, request.Endereco, request.DataSite, request.DataObra, request.FonteId, request.ObraId, request.CategoriaIds, bytes, nomeArquivo, request.ExtrairPaginas);
        return Ok(RetornoApi.Sucesso(resultado));
    }

    [HttpPut("publicacoes/{id:int}/categorias")]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> AtualizarCategorias(int id, [FromBody] AtualizarCategoriasRequest request)
    {
        await _service.AtualizarCategoriasPublicacaoAsync(id, request.CategoriaIds);
        return Ok(RetornoApi.Sucesso(message: "Categorias da publicação atualizadas."));
    }

    [HttpPost("publicacoes/{id:int}/versoes")]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> RegistrarNovaVersao(int id, [FromForm] NovaVersaoRequest request)
    {
        var (bytes, nomeArquivo) = await LerArquivoAsync(request.ArquivoPdf);
        var resultado = await _service.RegistrarNovaVersaoAsync(id, request.DataPublicacao, request.DataConferencia, bytes, nomeArquivo, request.ExtrairPaginas);
        return Ok(RetornoApi.Sucesso(resultado));
    }

    [HttpPost("publicacoes/{id:int}/versoes/{versaoId:int}/pdf")]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> AnexarPdfVersao(int id, int versaoId, [FromForm] AnexarPdfRequest request)
    {
        var (bytes, nomeArquivo) = await LerArquivoAsync(request.ArquivoPdf);
        var resultado = await _service.AnexarPdfVersaoAsync(versaoId, request.DataConferencia, bytes, nomeArquivo, request.ExtrairPaginas);
        return Ok(RetornoApi.Sucesso(resultado));
    }

    [HttpDelete("publicacoes/{id:int}/versoes/{versaoId:int}")]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> ExcluirVersao(int id, int versaoId)
    {
        await _service.TentarExcluirVersaoAsync(versaoId);
        return Ok(RetornoApi.Sucesso(message: "Versão removida."));
    }

    [HttpPost("publicacoes/{id:int}/paginas")]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> AdicionarPagina(int id, [FromBody] AdicionarPaginaRequest request)
    {
        var paginaId = await _service.AdicionarPaginaAsync(request.VersaoId, request.NumeroArquivo, request.NumeroImpresso, request.Texto);
        return Ok(RetornoApi.Sucesso(new { id = paginaId }, "Página indexada com sucesso."));
    }

    [HttpPost("fontes")]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> CriarFonte([FromBody] CriarFonteRequest request)
    {
        var id = await _service.CriarFonteAsync(request.Nome, request.Tipo, request.Endereco);
        return Ok(RetornoApi.Sucesso(new { id }, $"Fonte '{request.Nome}' cadastrada com sucesso."));
    }

    [HttpPost("categorias")]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> CriarCategoria([FromBody] CriarCategoriaRequest request)
    {
        var id = await _service.CriarCategoriaAsync(request.Nome, request.Descricao);
        return Ok(RetornoApi.Sucesso(new { id }, $"Categoria '{request.Nome}' cadastrada."));
    }

    [HttpPost("vinculos")]
    [Authorize(Policy = Politicas.Curador)]
    public async Task<ActionResult<RetornoApi>> CriarVinculo([FromBody] CriarVinculoRequest request)
    {
        await _service.CriarVinculoEdicaoAsync(request.PublicacaoAntigaId, request.PublicacaoRecenteId);
        return Ok(RetornoApi.Sucesso(message: "Vínculo entre edições cadastrado com sucesso."));
    }
}
