namespace Observatorio.Domain.Dtos;

public class VersaoResumoDto
{
    public int Id { get; set; }
    public int PublicacaoId { get; set; }
    public int NumeroVersao { get; set; }
    public DateTime DataPublicacao { get; set; }
    public bool Vigente { get; set; }
    public DateTime DataConferencia { get; set; }
    public bool TemArquivo { get; set; }
    public long TamanhoArquivoBytes { get; set; }
    public int QtdPaginas { get; set; }

    public bool TemPdfReal => TamanhoArquivoBytes > 100;

    public string TamanhoFormatado
    {
        get
        {
            if (TamanhoArquivoBytes <= 100) return "Sem PDF anexado";
            if (TamanhoArquivoBytes < 1024) return $"{TamanhoArquivoBytes} B";
            if (TamanhoArquivoBytes < 1024 * 1024) return $"{TamanhoArquivoBytes / 1024.0:0.0} KB";
            return $"{TamanhoArquivoBytes / (1024.0 * 1024.0):0.00} MB";
        }
    }
}
