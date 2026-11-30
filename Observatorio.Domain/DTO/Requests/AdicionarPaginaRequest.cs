namespace Observatorio.Domain.DTO.Requests;

public class AdicionarPaginaRequest
{
    public int VersaoId { get; set; }
    public int NumeroArquivo { get; set; }
    public int? NumeroImpresso { get; set; }
    public string Texto { get; set; } = string.Empty;
}
