namespace Observatorio.Domain.Dtos;

public class ResultadoBuscaDto
{
    public int PaginaId { get; set; }
    public int PublicacaoId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string EnderecoOficial { get; set; } = string.Empty;
    public int VersaoId { get; set; }
    public int NumeroVersao { get; set; }
    public bool Vigente { get; set; }
    public DateTime DataConferencia { get; set; }
    public int NumeroArquivo { get; set; }
    public int? NumeroImpresso { get; set; }
    public string TrechoDestacado { get; set; } = string.Empty;
    public string TextoCompleto { get; set; } = string.Empty;
    public float Relevancia { get; set; }
    public bool TemPdfReal { get; set; }
}
