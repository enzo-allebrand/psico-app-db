namespace Observatorio.Domain.Dtos;

public class PublicacaoResumoDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public DateTime? DataSite { get; set; }
    public DateTime? DataObra { get; set; }
    public string FonteNome { get; set; } = string.Empty;
    public string? ObraTitulo { get; set; }
    public int? VersaoVigenteId { get; set; }
    public int? NumeroVersaoVigente { get; set; }
    public DateTime? DataConferencia { get; set; }
    public int QtdCategorias { get; set; }
    public string Categorias { get; set; } = string.Empty;
    public int QtdPaginasVigentes { get; set; }
    public bool PossuiEdicaoMaisRecente { get; set; }
}
