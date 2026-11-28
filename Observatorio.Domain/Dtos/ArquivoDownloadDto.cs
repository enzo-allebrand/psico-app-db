namespace Observatorio.Domain.Dtos;

public class ArquivoDownloadDto
{
    public int VersaoId { get; set; }
    public string PublicacaoTitulo { get; set; } = string.Empty;
    public int NumeroVersao { get; set; }
    public byte[]? Arquivo { get; set; }
}
