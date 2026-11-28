namespace Observatorio.Web.Contracts;

public class CriarPublicacaoRequest
{
    public string Titulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public DateTime? DataSite { get; set; }
    public DateTime? DataObra { get; set; }
    public int FonteId { get; set; }
    public int? ObraId { get; set; }
    public int[]? CategoriaIds { get; set; }
    public IFormFile? ArquivoPdf { get; set; }
    public bool ExtrairPaginas { get; set; } = true;
}
