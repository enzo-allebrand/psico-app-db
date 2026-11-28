namespace Observatorio.Domain.Entities;

public class VersaoArquivo
{
    public int Id { get; set; }
    public int PublicacaoId { get; set; }
    public int NumeroVersao { get; set; }
    public DateTime DataPublicacao { get; set; }
    public bool Vigente { get; set; }
    public byte[]? Arquivo { get; set; }
    public DateTime DataConferencia { get; set; }
}
