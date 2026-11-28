namespace Observatorio.Web.Contracts;

public class AdicionarItemListaRequest
{
    public int ListaId { get; set; }
    public int PublicacaoId { get; set; }
    public int? PaginaId { get; set; }
}
