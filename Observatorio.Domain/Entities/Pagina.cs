namespace Observatorio.Domain.Entities;

public class Pagina
{
    public int Id { get; set; }
    public int VersaoId { get; set; }
    public int NumeroArquivo { get; set; }
    public int? NumeroImpresso { get; set; }
    public string Texto { get; set; } = string.Empty;
}
