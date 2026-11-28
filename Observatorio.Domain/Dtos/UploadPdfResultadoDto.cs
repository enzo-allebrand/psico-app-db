namespace Observatorio.Domain.Dtos;

public class UploadPdfResultadoDto
{
    public int VersaoId { get; set; }
    public int PaginasIndexadas { get; set; }
    public string Mensagem { get; set; } = string.Empty;
}
