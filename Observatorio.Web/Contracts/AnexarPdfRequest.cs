namespace Observatorio.Web.Contracts;

public class AnexarPdfRequest
{
    public DateTime DataConferencia { get; set; }
    public IFormFile? ArquivoPdf { get; set; }
    public bool ExtrairPaginas { get; set; } = true;
}
