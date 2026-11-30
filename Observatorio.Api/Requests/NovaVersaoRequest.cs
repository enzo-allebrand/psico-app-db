namespace Observatorio.Api.Requests;

public class NovaVersaoRequest
{
    public DateTime DataPublicacao { get; set; }
    public DateTime DataConferencia { get; set; }
    public IFormFile? ArquivoPdf { get; set; }
    public bool ExtrairPaginas { get; set; } = true;
}
