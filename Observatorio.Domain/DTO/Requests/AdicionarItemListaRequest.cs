namespace Observatorio.Domain.DTO.Requests;

public class AdicionarItemListaRequest
{
    public int ListaId { get; set; }
    public int PublicacaoId { get; set; }
    public int? PaginaId { get; set; }
}
