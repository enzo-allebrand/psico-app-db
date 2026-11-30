namespace Observatorio.Domain.DTO.Requests;

public class CriarAnotacaoRequest
{
    public int PaginaId { get; set; }
    public string Trecho { get; set; } = string.Empty;
}
